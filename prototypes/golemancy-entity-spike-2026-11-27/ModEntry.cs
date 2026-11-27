// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a mod-owned golem (not an NPC, never saved) be drawn in the world, pathfind around
// obstacles, follow the player across locations and leave no trace in the save, at negligible cost?
// Date: 2026-11-27
//
// The golem is a plain C# object: a location name, a pixel position and a path queue. It is never
// added to GameLocation.characters, so the save never sees it. It is drawn by this mod each frame.
// Keys (suppressed so vanilla never sees them, only when the player is free):
//   G spawn/despawn next to you   H walk to the tile under the cursor   K follow on/off
//   L swap pathfinder (own A* / vanilla)   O cycle draw mode   P report
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Mods;
using StardewValley.Pathfinding;

namespace GolemancyEntitySpike
{
    internal sealed class Golem
    {
        public string Location;
        public Vector2 Pixel;                  // top-left of the tile it stands on, world pixels
        public readonly Queue<Point> Path = new();
        public Point Goal = new(-1, -1);
        public int StopDist;
        public bool Moving => this.Path.Count > 0;
        public Point Tile => new((int)((this.Pixel.X + 32) / 64), (int)((this.Pixel.Y + 32) / 64));
    }

    public sealed class ModEntry : Mod
    {
        private const float Speed = 3f;              // px per tick; the player walks ~5
        private const int FollowRepathTicks = 30;
        private const int FollowDistance = 2;        // start walking when farther than this
        private const int SearchLimit = 4000;        // nodes

        private static readonly string[] DrawModes = { "RenderedStep(World_Sorted)", "RenderingStep(World_Sorted)", "RenderedWorld" };
        private static readonly Point[] Dirs = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

        private Golem golem;
        private bool following, useVanilla;
        private int drawMode;
        private bool drawErrorLogged;
        private long tick, lastRepathTick;
        private Point lastPlayerTile;

        // metrics
        private int pathsOk, pathsFail, repaths, warps, nodesMax;
        private double pathMsTotal, pathMsMax, updMsTotal, updMsMax, drawMsTotal, drawMsMax;
        private long updCount, drawCount;

        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.GameLoop.Saving += (_, _) => this.Monitor.Log($"[SAVE] Saving. Golem is mod state only ({(this.golem == null ? "none" : this.golem.Location)}); nothing was added to any location.", LogLevel.Info);
            helper.Events.GameLoop.Saved += (_, _) => this.Monitor.Log("[SAVE] Saved without error.", LogLevel.Info);
            helper.Events.GameLoop.ReturnedToTitle += (_, _) => { this.golem = null; this.following = false; };
            helper.Events.Player.Warped += this.OnWarped;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            helper.Events.Display.RenderedStep += (_, e) => { if (this.drawMode == 0 && e.Step == RenderSteps.World_Sorted) this.Draw(e.SpriteBatch); };
            helper.Events.Display.RenderingStep += (_, e) => { if (this.drawMode == 1 && e.Step == RenderSteps.World_Sorted) this.Draw(e.SpriteBatch); };
            helper.Events.Display.RenderedWorld += (_, e) => { if (this.drawMode == 2) this.Draw(e.SpriteBatch); };
            this.Monitor.Log("Entity spike ready. G spawn, H go to cursor, K follow, L pathfinder, O draw mode, P report.", LogLevel.Info);
        }

        // ---- input ---------------------------------------------------------------------------
        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || !Context.IsPlayerFree)
                return;
            Farmer p = Game1.player;
            switch (e.Button)
            {
                case SButton.G:
                    this.Helper.Input.Suppress(e.Button);
                    if (this.golem == null)
                    {
                        Point at = this.FreeTileNear(p.currentLocation, ToPoint(p.Tile));
                        this.golem = new Golem { Location = p.currentLocation.NameOrUniqueName, Pixel = new Vector2(at.X * 64, at.Y * 64) };
                        this.Monitor.Log($"Golem spawned in {this.golem.Location} at {at}.", LogLevel.Info);
                    }
                    else
                    {
                        this.golem = null;
                        this.following = false;
                        this.Monitor.Log("Golem despawned.", LogLevel.Info);
                    }
                    break;
                case SButton.H:
                    this.Helper.Input.Suppress(e.Button);
                    if (this.golem == null || this.golem.Location != p.currentLocation.NameOrUniqueName)
                    {
                        this.Monitor.Log("No golem here.", LogLevel.Info);
                        break;
                    }
                    this.following = false;
                    Point goal = ToPoint(e.Cursor.Tile);
                    bool ok = this.PathTo(goal, 0, "go-to");
                    if (!ok)
                        ok = this.PathTo(goal, 1, "go-to (adjacent)");
                    break;
                case SButton.K:
                    this.Helper.Input.Suppress(e.Button);
                    if (this.golem == null)
                        break;
                    this.following = !this.following;
                    this.lastRepathTick = 0;
                    this.Monitor.Log($"Follow {(this.following ? "ON" : "OFF")}.", LogLevel.Info);
                    break;
                case SButton.L:
                    this.Helper.Input.Suppress(e.Button);
                    this.useVanilla = !this.useVanilla;
                    this.Monitor.Log($"Pathfinder: {(this.useVanilla ? "vanilla PathFindController.findPathForNPCSchedules" : "own A*")}.", LogLevel.Info);
                    break;
                case SButton.O:
                    this.Helper.Input.Suppress(e.Button);
                    this.drawMode = (this.drawMode + 1) % DrawModes.Length;
                    this.drawErrorLogged = false;
                    this.Monitor.Log($"Draw mode: {DrawModes[this.drawMode]}.", LogLevel.Info);
                    break;
                case SButton.P:
                    this.Helper.Input.Suppress(e.Button);
                    this.Report();
                    break;
            }
        }

        // ---- update --------------------------------------------------------------------------
        private void OnUpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || this.golem == null)
                return;
            this.tick = e.Ticks;
            var sw = Stopwatch.StartNew();

            Farmer p = Game1.player;
            if (this.following && p.currentLocation?.NameOrUniqueName == this.golem.Location)
            {
                Point pt = ToPoint(p.Tile);
                int d = Manhattan(this.golem.Tile, pt);
                bool due = this.tick - this.lastRepathTick >= FollowRepathTicks;
                if (d > FollowDistance && due && (pt != this.lastPlayerTile || !this.golem.Moving))
                {
                    this.PathTo(pt, 1, null);
                    this.lastRepathTick = this.tick;
                    this.lastPlayerTile = pt;
                }
            }
            this.Step();

            sw.Stop();
            this.updCount++;
            this.updMsTotal += sw.Elapsed.TotalMilliseconds;
            this.updMsMax = Math.Max(this.updMsMax, sw.Elapsed.TotalMilliseconds);
        }

        private void Step()
        {
            Golem g = this.golem;
            if (!g.Moving)
                return;
            GameLocation loc = Game1.getLocationFromName(g.Location);
            if (loc == null)
                return;
            Point next = g.Path.Peek();
            if (!this.Passable(loc, next))
            {
                // something appeared on the path (player placed an object, etc.)
                this.repaths++;
                g.Path.Clear();
                this.PathTo(g.Goal, g.StopDist, "repath");
                return;
            }
            var target = new Vector2(next.X * 64, next.Y * 64);
            Vector2 delta = target - g.Pixel;
            float dist = delta.Length();
            if (dist <= Speed)
            {
                g.Pixel = target;
                g.Path.Dequeue();
            }
            else
                g.Pixel += delta / dist * Speed;
        }

        private void OnWarped(object sender, WarpedEventArgs e)
        {
            if (!e.IsLocalPlayer || this.golem == null || !this.following)
                return;
            if (this.golem.Location != e.OldLocation.NameOrUniqueName)
                return;
            Point at = this.FreeTileNear(e.NewLocation, ToPoint(e.Player.Tile));
            this.golem.Location = e.NewLocation.NameOrUniqueName;
            this.golem.Pixel = new Vector2(at.X * 64, at.Y * 64);
            this.golem.Path.Clear();
            this.warps++;
            this.Monitor.Log($"[WARP] Golem followed {e.OldLocation.NameOrUniqueName} -> {e.NewLocation.NameOrUniqueName}, placed at {at} (player at {ToPoint(e.Player.Tile)}).", LogLevel.Info);
        }

        private void OnDayStarted(object sender, DayStartedEventArgs e)
        {
            if (this.golem == null || !this.following)
                return;
            Farmer p = Game1.player;
            Point at = this.FreeTileNear(p.currentLocation, ToPoint(p.Tile));
            this.golem.Location = p.currentLocation.NameOrUniqueName;
            this.golem.Pixel = new Vector2(at.X * 64, at.Y * 64);
            this.golem.Path.Clear();
            this.Monitor.Log($"[DAY] New day: golem placed next to the player in {this.golem.Location} at {at}.", LogLevel.Info);
        }

        // ---- pathfinding ---------------------------------------------------------------------
        private bool PathTo(Point goal, int stopDist, string why)
        {
            Golem g = this.golem;
            GameLocation loc = Game1.getLocationFromName(g.Location);
            if (loc == null)
                return false;
            Point start = g.Tile;
            int nodes = -1;
            var sw = Stopwatch.StartNew();
            List<Point> path;
            if (this.useVanilla)
            {
                Stack<Point> st = PathFindController.findPathForNPCSchedules(start, goal, loc, SearchLimit, null); // no NPC: the golem is not one
                path = st == null ? null : TrimToStop(st.ToList(), goal, stopDist);
            }
            else
                path = this.AStar(loc, start, goal, stopDist, out nodes);
            sw.Stop();

            double ms = sw.Elapsed.TotalMilliseconds;
            this.pathMsTotal += ms;
            this.pathMsMax = Math.Max(this.pathMsMax, ms);
            this.nodesMax = Math.Max(this.nodesMax, nodes);
            string pf = this.useVanilla ? "vanilla" : "A*";

            if (path == null)
            {
                this.pathsFail++;
                this.Monitor.Log($"[PATH] {pf} FAILED {start} -> {goal} stop={stopDist} in {ms:0.000} ms ({why ?? "follow"}).", LogLevel.Info);
                g.Path.Clear();
                return false;
            }
            this.pathsOk++;
            g.Path.Clear();
            foreach (Point pt in path)
                if (pt != start || g.Path.Count > 0)
                    g.Path.Enqueue(pt);
            g.Goal = goal;
            g.StopDist = stopDist;
            if (why != null)
                this.Monitor.Log($"[PATH] {pf} {start} -> {goal} stop={stopDist}: {g.Path.Count} steps, {ms:0.000} ms, nodes={nodes} ({why}).", LogLevel.Info);
            return true;
        }

        private static List<Point> TrimToStop(List<Point> path, Point goal, int stopDist)
        {
            var outPath = new List<Point>();
            foreach (Point p in path)
            {
                outPath.Add(p);
                if (Manhattan(p, goal) <= stopDist)
                    break;
            }
            return outPath;
        }

        private List<Point> AStar(GameLocation loc, Point start, Point goal, int stopDist, out int nodes)
        {
            var open = new PriorityQueue<Point, int>();
            var came = new Dictionary<Point, Point>();
            var cost = new Dictionary<Point, int> { [start] = 0 };
            var closed = new HashSet<Point>();
            open.Enqueue(start, Manhattan(start, goal));
            nodes = 0;
            while (open.Count > 0 && nodes < SearchLimit)
            {
                Point cur = open.Dequeue();
                if (!closed.Add(cur))
                    continue;
                nodes++;
                if (Manhattan(cur, goal) <= stopDist)
                {
                    var path = new List<Point>();
                    for (Point c = cur; c != start; c = came[c])
                        path.Add(c);
                    path.Reverse();
                    return path;
                }
                foreach (Point d in Dirs)
                {
                    var n = new Point(cur.X + d.X, cur.Y + d.Y);
                    if (closed.Contains(n) || !this.Passable(loc, n))
                        continue;
                    int nc = cost[cur] + 1;
                    if (!cost.TryGetValue(n, out int old) || nc < old)
                    {
                        cost[n] = nc;
                        came[n] = cur;
                        open.Enqueue(n, nc + Manhattan(n, goal));
                    }
                }
            }
            return null;
        }

        private bool Passable(GameLocation loc, Point t)
        {
            var v = new Vector2(t.X, t.Y);
            if (!loc.isTileOnMap(v) || loc.isWaterTile(t.X, t.Y) || !loc.isTilePassable(v))
                return false;
            // the golem walks through farmers and NPCs; anything else that blocks the player blocks it
            CollisionMask mask = CollisionMask.All & ~CollisionMask.Farmers & ~CollisionMask.Characters;
            return !loc.IsTileBlockedBy(v, mask, CollisionMask.All, false);
        }

        private Point FreeTileNear(GameLocation loc, Point center)
        {
            foreach (Point d in Dirs)
            {
                var n = new Point(center.X + d.X, center.Y + d.Y);
                if (this.Passable(loc, n))
                    return n;
            }
            return center;
        }

        // ---- drawing -------------------------------------------------------------------------
        private void Draw(SpriteBatch b)
        {
            Golem g = this.golem;
            if (g == null || Game1.currentLocation?.NameOrUniqueName != g.Location)
                return;
            var sw = Stopwatch.StartNew();
            try
            {
                float depth = Math.Clamp((g.Pixel.Y + 63) / 10000f, 0f, 1f);
                float bob = g.Moving ? (float)Math.Sin(Game1.ticks / 6.0) * 2f : 0f;

                Texture2D sh = Game1.shadowTexture;
                b.Draw(sh, Game1.GlobalToLocal(Game1.viewport, new Vector2(g.Pixel.X + 32, g.Pixel.Y + 58)), sh.Bounds, Color.White,
                    0f, new Vector2(sh.Bounds.Center.X, sh.Bounds.Center.Y), 4f, SpriteEffects.None, Math.Max(0f, depth - 0.0001f));

                Vector2 body = Game1.GlobalToLocal(Game1.viewport, new Vector2(g.Pixel.X + 10, g.Pixel.Y + 64 - 76 + bob));
                b.Draw(Game1.staminaRect, new Rectangle((int)body.X, (int)body.Y, 44, 76), null, new Color(118, 112, 102),
                    0f, Vector2.Zero, SpriteEffects.None, depth);
                b.Draw(Game1.staminaRect, new Rectangle((int)body.X + 16, (int)body.Y + 22, 12, 12), null, this.following ? new Color(255, 190, 60) : new Color(150, 120, 70),
                    0f, Vector2.Zero, SpriteEffects.None, Math.Min(1f, depth + 0.00001f));

                foreach (Point pt in g.Path)
                {
                    Vector2 dot = Game1.GlobalToLocal(Game1.viewport, new Vector2(pt.X * 64 + 28, pt.Y * 64 + 28));
                    b.Draw(Game1.staminaRect, new Rectangle((int)dot.X, (int)dot.Y, 8, 8), null, Color.White * 0.6f,
                        0f, Vector2.Zero, SpriteEffects.None, 0.99f);
                }
            }
            catch (Exception ex)
            {
                if (!this.drawErrorLogged)
                {
                    this.drawErrorLogged = true;
                    this.Monitor.Log($"[DRAW] {DrawModes[this.drawMode]} failed: {ex.GetType().Name}: {ex.Message}", LogLevel.Warn);
                }
            }
            sw.Stop();
            this.drawCount++;
            this.drawMsTotal += sw.Elapsed.TotalMilliseconds;
            this.drawMsMax = Math.Max(this.drawMsMax, sw.Elapsed.TotalMilliseconds);
        }

        // ---- report --------------------------------------------------------------------------
        private void Report()
        {
            string Avg(double total, long n) => n == 0 ? "-" : (total / n).ToString("0.000");
            this.Monitor.Log(
                "\n===== ENTITY SPIKE SUMMARY =====\n" +
                $"  golem: {(this.golem == null ? "none" : $"{this.golem.Location} {this.golem.Tile}")}, follow={this.following}, pathfinder={(this.useVanilla ? "vanilla" : "A*")}, draw={DrawModes[this.drawMode]}\n" +
                $"  paths ok={this.pathsOk} failed={this.pathsFail} repaths={this.repaths} warps={this.warps}\n" +
                $"  path search: avg {Avg(this.pathMsTotal, this.pathsOk + this.pathsFail)} ms, max {this.pathMsMax:0.000} ms, max nodes {this.nodesMax}\n" +
                $"  update: avg {Avg(this.updMsTotal, this.updCount)} ms, max {this.updMsMax:0.000} ms over {this.updCount} ticks\n" +
                $"  draw:   avg {Avg(this.drawMsTotal, this.drawCount)} ms, max {this.drawMsMax:0.000} ms over {this.drawCount} frames\n",
                LogLevel.Alert);
        }

        private static Point ToPoint(Vector2 v) => new((int)v.X, (int)v.Y);
        private static int Manhattan(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }
}
