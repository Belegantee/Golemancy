// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can we reliably capture the player's watering, harvesting, shipping and can refills
//           in Stardew 1.6 using only SMAPI events + per-tick state diff (no Harmony)?
// Date: 2026-11-27
//
// How it works: there is no SMAPI event for "a tile was watered", "a crop was harvested" or
// "an item went into the shipping bin" (TerrainFeatureListChanged only fires on add/remove,
// ChestInventoryChanged is for chests). So every tick we diff the state we care about and
// attribute each change to the local player using corroborating evidence:
//   water   : HoeDirt.isWatered() false->true  + the local player's WateringCan.WaterLeft dropped
//   harvest : HoeDirt.readyForHarvest() true->false + the harvest item entered the local inventory
//   ship    : shipping bin contents grew        + the same item left the local inventory
//   refill  : WateringCan.WaterLeft went up      (+ the grab tile can refill, as evidence)
// Anything that changed without evidence is counted as "unattributed" (other players,
// sprinklers, scythe drops, ...). F8 prints a summary and writes capture-log.csv; F9 resets.

using System.Diagnostics;
using System.Text;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;

namespace GolemancyCaptureSpike
{
    internal enum Kind { Water, Harvest, Ship, Refill }

    internal sealed record Observed(Kind Kind, string Location, int X, int Y, string ItemId, int Qty,
        long Tick, int TimeOfDay, long TeacherId, string Evidence);

    internal struct SoilSnap
    {
        public bool Watered;
        public bool Ready;
        public string HarvestId;
    }

    public sealed class ModEntry : Mod
    {
        // Tuning (spike only; production values go to ModConfig)
        private const int MatchWindowTicks = 6;      // how far apart cause and evidence may be
        private const int WaterReachTiles = 6;       // charged can covers several tiles around the player
        private const int PendingExpiryTicks = 12;   // give up matching a harvest after this

        private readonly Dictionary<Vector2, SoilSnap> soil = new();
        private string soilLocation;

        private int lastWater = -1;
        private long lastCanDropTick = -999;
        private int canDropBudget;                   // pours left to attribute from the last drop

        private Dictionary<string, int> binSnap;
        private readonly List<(long Tick, string Id, int Qty)> recentAdds = new();
        private readonly List<(long Tick, string Id, int Qty)> recentRemoves = new();
        private readonly List<(long Tick, string Loc, Vector2 Tile, string Id)> pendingHarvests = new();
        private readonly List<(long Tick, string Loc, Vector2 Tile, string Id, int Qty)> pendingShips = new();

        private readonly List<Observed> observed = new();
        private readonly Dictionary<string, int> unattributed = new();
        private long tick;
        private double scanMsTotal, scanMsMax;
        private long scanCount;

        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
            helper.Events.Player.InventoryChanged += this.OnInventoryChanged;
            helper.Events.Player.Warped += (_, _) => this.soilLocation = null;
            helper.Events.GameLoop.DayStarted += (_, _) => { this.soilLocation = null; this.binSnap = null; };
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            this.Monitor.Log("Capture spike ready. Play normally; F7 = ripen crops here (debug), F8 = summary + CSV, F9 = reset counters.", LogLevel.Info);
        }

        // ---- inventory evidence -------------------------------------------------------------
        private void OnInventoryChanged(object sender, InventoryChangedEventArgs e)
        {
            if (!e.IsLocalPlayer)
                return;
            foreach (Item item in e.Added)
                this.recentAdds.Add((this.tick, item.ItemId, item.Stack));
            foreach (Item item in e.Removed)
                this.recentRemoves.Add((this.tick, item.ItemId, item.Stack));
            foreach (ItemStackSizeChange change in e.QuantityChanged)
            {
                int delta = change.NewSize - change.OldSize;
                if (delta > 0)
                    this.recentAdds.Add((this.tick, change.Item.ItemId, delta));
                else if (delta < 0)
                    this.recentRemoves.Add((this.tick, change.Item.ItemId, -delta));
            }
        }

        // ---- per-tick diff ------------------------------------------------------------------
        private void OnUpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;
            this.tick = e.Ticks;
            Farmer player = Game1.player;
            GameLocation loc = player.currentLocation;
            if (loc == null)
                return;

            this.TrackCan(player, loc);

            var sw = Stopwatch.StartNew();
            this.DiffSoil(player, loc);
            sw.Stop();
            this.scanCount++;
            this.scanMsTotal += sw.Elapsed.TotalMilliseconds;
            this.scanMsMax = Math.Max(this.scanMsMax, sw.Elapsed.TotalMilliseconds);

            this.MatchPendingHarvests(player);
            this.DiffShippingBin(player);
            this.MatchPendingShips(player);

            this.recentAdds.RemoveAll(a => this.tick - a.Tick > PendingExpiryTicks);
            this.recentRemoves.RemoveAll(r => this.tick - r.Tick > PendingExpiryTicks);
        }

        private void TrackCan(Farmer player, GameLocation loc)
        {
            if (player.CurrentTool is not WateringCan can)
            {
                this.lastWater = -1;
                return;
            }
            int water = can.WaterLeft;
            if (this.lastWater >= 0)
            {
                if (water < this.lastWater)
                {
                    this.lastCanDropTick = this.tick;
                    this.canDropBudget += this.lastWater - water;
                }
                else if (water > this.lastWater)
                {
                    Vector2 grab = player.GetGrabTile();
                    bool refillTile = loc.CanRefillWateringCanOnTile((int)grab.X, (int)grab.Y);
                    this.Emit(new Observed(Kind.Refill, loc.NameOrUniqueName, (int)grab.X, (int)grab.Y, can.ItemId,
                        water - this.lastWater, this.tick, Game1.timeOfDay, player.UniqueMultiplayerID,
                        refillTile ? "waterLeft-up + refill-tile" : "waterLeft-up (grab tile not a refill tile)"));
                }
            }
            this.lastWater = water;
        }

        private void DiffSoil(Farmer player, GameLocation loc)
        {
            string locName = loc.NameOrUniqueName;
            bool rebuild = this.soilLocation != locName;
            if (rebuild)
            {
                this.soil.Clear();
                this.soilLocation = locName;
            }

            bool bottomless = player.CurrentTool is WateringCan c && c.IsBottomless;
            Vector2 playerTile = player.Tile;

            foreach (KeyValuePair<Vector2, TerrainFeature> pair in loc.terrainFeatures.Pairs)
            {
                if (pair.Value is not HoeDirt dirt)
                    continue;
                var now = new SoilSnap
                {
                    Watered = dirt.isWatered(),
                    Ready = dirt.readyForHarvest(),
                    HarvestId = dirt.crop?.indexOfHarvest.Value,
                };

                if (!rebuild && this.soil.TryGetValue(pair.Key, out SoilSnap was))
                {
                    // watering
                    if (!was.Watered && now.Watered)
                    {
                        bool near = Vector2.Distance(pair.Key, playerTile) <= WaterReachTiles;
                        bool canEvidence = this.tick - this.lastCanDropTick <= MatchWindowTicks && this.canDropBudget > 0;
                        bool bottomlessEvidence = bottomless && player.UsingTool;
                        if (near && (canEvidence || bottomlessEvidence))
                        {
                            if (canEvidence)
                                this.canDropBudget--;
                            this.Emit(new Observed(Kind.Water, locName, (int)pair.Key.X, (int)pair.Key.Y, null, 1,
                                this.tick, Game1.timeOfDay, player.UniqueMultiplayerID,
                                canEvidence ? "watered + can dropped" : "watered + bottomless can in use"));
                        }
                        else
                            this.Unattributed("water", $"{locName} {pair.Key} near={near} canEvidence={canEvidence}");
                    }

                    // harvest: ready -> not ready (crop removed, or a regrowing crop reset)
                    if (was.Ready && !now.Ready)
                        this.pendingHarvests.Add((this.tick, locName, pair.Key, was.HarvestId));
                }
                this.soil[pair.Key] = now;
            }

            if (this.tick - this.lastCanDropTick > MatchWindowTicks)
                this.canDropBudget = 0;
        }

        private void MatchPendingHarvests(Farmer player)
        {
            for (int i = this.pendingHarvests.Count - 1; i >= 0; i--)
            {
                var h = this.pendingHarvests[i];
                int hit = this.recentAdds.FindIndex(a => a.Id == h.Id && Math.Abs(a.Tick - h.Tick) <= MatchWindowTicks);
                if (hit >= 0)
                {
                    var add = this.recentAdds[hit];
                    this.recentAdds.RemoveAt(hit);
                    this.Emit(new Observed(Kind.Harvest, h.Loc, (int)h.Tile.X, (int)h.Tile.Y, h.Id, add.Qty,
                        h.Tick, Game1.timeOfDay, player.UniqueMultiplayerID, "ready->not-ready + item into inventory"));
                    this.pendingHarvests.RemoveAt(i);
                }
                else if (this.tick - h.Tick > PendingExpiryTicks)
                {
                    this.Unattributed("harvest", $"{h.Loc} {h.Tile} item={h.Id} (no matching inventory add: scythe drop, other player, or full inventory?)");
                    this.pendingHarvests.RemoveAt(i);
                }
            }
        }

        private void DiffShippingBin(Farmer player)
        {
            Farm farm = Game1.getFarm();
            if (farm == null)
                return;
            var now = new Dictionary<string, int>();
            foreach (Item item in farm.getShippingBin(player))
            {
                if (item == null)
                    continue;
                now[item.ItemId] = now.GetValueOrDefault(item.ItemId) + item.Stack;
            }

            if (this.binSnap != null)
            {
                foreach (var (id, qty) in now)
                {
                    int grew = qty - this.binSnap.GetValueOrDefault(id);
                    if (grew <= 0)
                        continue;
                    // SMAPI raises InventoryChanged on the tick AFTER the change, so queue and match both ways
                    Vector2 t = player.Tile;
                    this.pendingShips.Add((this.tick, player.currentLocation?.NameOrUniqueName, t, id, grew));
                }
            }
            this.binSnap = now;
        }

        private void MatchPendingShips(Farmer player)
        {
            for (int i = this.pendingShips.Count - 1; i >= 0; i--)
            {
                var s = this.pendingShips[i];
                int hit = this.recentRemoves.FindIndex(r => r.Id == s.Id && Math.Abs(r.Tick - s.Tick) <= MatchWindowTicks);
                if (hit >= 0)
                {
                    this.recentRemoves.RemoveAt(hit);
                    this.Emit(new Observed(Kind.Ship, s.Loc, (int)s.Tile.X, (int)s.Tile.Y, s.Id, s.Qty,
                        s.Tick, Game1.timeOfDay, player.UniqueMultiplayerID, "bin grew + same item left inventory"));
                    this.pendingShips.RemoveAt(i);
                }
                else if (this.tick - s.Tick > PendingExpiryTicks)
                {
                    this.Unattributed("ship", $"item={s.Id} +{s.Qty} at t={s.Tick} (no matching inventory removal; recent removals: {string.Join(", ", this.recentRemoves.Select(r => $"{r.Id}x{r.Qty}@{r.Tick}"))})");
                    this.pendingShips.RemoveAt(i);
                }
            }
        }

        // ---- output -------------------------------------------------------------------------
        private void Emit(Observed o)
        {
            this.observed.Add(o);
            this.Monitor.Log($"[CAPTURE] {o.Kind,-7} {o.Location} ({o.X},{o.Y}) item={o.ItemId ?? "-"} x{o.Qty} t={o.TimeOfDay} :: {o.Evidence}", LogLevel.Info);
        }

        private void Unattributed(string kind, string detail)
        {
            this.unattributed[kind] = this.unattributed.GetValueOrDefault(kind) + 1;
            this.Monitor.Log($"[UNATTRIBUTED] {kind}: {detail}", LogLevel.Debug);
        }

        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;
            if (e.Button == SButton.F8)
                this.Report();
            else if (e.Button == SButton.F9)
            {
                this.observed.Clear();
                this.unattributed.Clear();
                this.scanMsTotal = this.scanMsMax = 0;
                this.scanCount = 0;
                this.Monitor.Log("Counters reset. Start the scripted session now.", LogLevel.Info);
            }
            else if (e.Button == SButton.F7 && Context.IsMainPlayer)
            {
                // debug helper: ripen every crop here so harvest/ship can be tested on day 1
                int n = 0;
                foreach (var pair in Game1.player.currentLocation.terrainFeatures.Pairs)
                {
                    if (pair.Value is HoeDirt dirt && dirt.crop != null && !dirt.readyForHarvest())
                    {
                        dirt.crop.growCompletely();
                        n++;
                    }
                }
                this.Monitor.Log($"[DEBUG] Ripened {n} crops in {Game1.player.currentLocation.NameOrUniqueName}.", LogLevel.Info);
            }
        }

        private void Report()
        {
            var sb = new StringBuilder("\n===== CAPTURE SPIKE SUMMARY =====\n");
            foreach (Kind k in Enum.GetValues<Kind>())
                sb.AppendLine($"  captured {k,-7}: {this.observed.Count(o => o.Kind == k)}");
            foreach (var (k, n) in this.unattributed)
                sb.AppendLine($"  unattributed {k,-7}: {n}");
            double avg = this.scanCount == 0 ? 0 : this.scanMsTotal / this.scanCount;
            sb.AppendLine($"  soil scan: avg {avg:0.000} ms, max {this.scanMsMax:0.000} ms over {this.scanCount} ticks");
            this.Monitor.Log(sb.ToString(), LogLevel.Alert);

            string path = Path.Combine(this.Helper.DirectoryPath, "capture-log.csv");
            var lines = new List<string> { "kind,location,x,y,item,qty,tick,time,teacher,evidence" };
            lines.AddRange(this.observed.Select(o => $"{o.Kind},{o.Location},{o.X},{o.Y},{o.ItemId},{o.Qty},{o.Tick},{o.TimeOfDay},{o.TeacherId},\"{o.Evidence}\""));
            File.WriteAllLines(path, lines);
            this.Monitor.Log($"Wrote {this.observed.Count} rows to {path}", LogLevel.Info);
        }
    }
}
