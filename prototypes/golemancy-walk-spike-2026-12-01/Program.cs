// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a small MLP choose every step (learned walking and following) on a Stardew-like grid,
// with a minimal factory pre-training giving clumsy "first steps", and improve by imitating the
// player's steps, at an acceptable stuck rate and cost?
// Date: 2026-12-01
//
// Each tick the golem scores its legal moves (N, E, S, W, stay) with a per-candidate MLP + softmax,
// like the decision contract. It only sees local "senses": direction to the target, a vision window
// of radius R (shortest-path progress inside the window only), what the next tile is (path, crop,
// grass), how often it was there recently, momentum, and the player's heading. No global planner.
// Teachers: a generic shortest-path walker (factory pre-training) and a "player" who prefers paths
// and avoids crops (the style the golem should pick up from watching). Fallback if this fails: A*.
using System.Diagnostics;

namespace GolemancyWalkSpike
{
    /// <summary>
    /// What a tile is, as the golem sees it (2026-12-10: it tells apart what is around it). Debris = something it can clear
    /// itself right now (weeds, twig, small stone; more by tier): walkable, at the cost of clearing it. Fence = built by the
    /// player, never touched. Hard = trees, stumps, boulders: not for its hands yet. Block = anything else in the way.
    /// </summary>
    public enum Tl { Grass, Path, Crop, Block, Water, Debris, Fence, Hard }
    public readonly record struct P(int X, int Y);

    public sealed class Map
    {
        public const int W = 24, H = 18;
        public readonly Tl[,] T = new Tl[W, H];
        public readonly List<P> Pois = new();
        public bool In(int x, int y) => x >= 0 && y >= 0 && x < W && y < H;
        public bool Pass(int x, int y) => this.In(x, y) && (this.T[x, y] <= Tl.Crop || this.T[x, y] == Tl.Debris);
        public bool Pass(P p) => this.Pass(p.X, p.Y);

        public static Map Gen(Random r, double clutter = 1.0)
        {
            var m = new Map();
            // path network: two L-shaped paths
            for (int k = 0; k < 2; k++)
            {
                int x0 = r.Next(1, W - 1), y0 = r.Next(1, H - 1), x1 = r.Next(1, W - 1), y1 = r.Next(1, H - 1);
                for (int x = Math.Min(x0, x1); x <= Math.Max(x0, x1); x++) m.T[x, y0] = Tl.Path;
                for (int y = Math.Min(y0, y1); y <= Math.Max(y0, y1); y++) m.T[x1, y] = Tl.Path;
            }
            // crop field
            int cw = r.Next(4, 7), ch = r.Next(3, 5), cx = r.Next(1, W - cw - 1), cy = r.Next(1, H - ch - 1);
            for (int x = cx; x < cx + cw; x++) for (int y = cy; y < cy + ch; y++) if (m.T[x, y] == Tl.Grass) m.T[x, y] = Tl.Crop;
            // pond
            int pw = r.Next(2, 5), ph = r.Next(2, 4), px = r.Next(0, W - pw), py = r.Next(0, H - ph);
            for (int x = px; x < px + pw; x++) for (int y = py; y < py + ph; y++) m.T[x, y] = Tl.Water;
            // fence line with one or two gaps
            int fences = clutter >= 1.5 ? 3 : 1;
            for (int f = 0; f < fences; f++)
            {
                bool horiz = r.Next(2) == 0;
                int len = r.Next(8, 15), fx = r.Next(1, W - (horiz ? len : 1)), fy = r.Next(1, H - (horiz ? 1 : len));
                int gap1 = r.Next(1, len - 1), gap2 = r.Next(1, len - 1);
                for (int i = 0; i < len; i++)
                {
                    if (i == gap1 || i == gap2) continue;
                    int x = horiz ? fx + i : fx, y = horiz ? fy : fy + i;
                    if (m.T[x, y] != Tl.Water) m.T[x, y] = Tl.Fence;
                }
            }
            // rock and tree clusters
            int blobs = (int)(r.Next(6, 11) * clutter);
            for (int b = 0; b < blobs; b++)
            {
                int bx = r.Next(W), by = r.Next(H), n = r.Next(1, 6);
                for (int i = 0; i < n; i++)
                {
                    int x = Math.Clamp(bx + r.Next(-1, 2), 0, W - 1), y = Math.Clamp(by + r.Next(-1, 2), 0, H - 1);
                    if (m.T[x, y] == Tl.Grass) m.T[x, y] = Tl.Hard;
                }
            }
            // debris the golem can clear on its way (weeds, twigs, small stones), alone and in small patches
            int litter = (int)(r.Next(4, 12) * clutter);
            for (int b = 0; b < litter; b++)
            {
                int bx = r.Next(W), by = r.Next(H), n = r.Next(1, 4);
                for (int i = 0; i < n; i++)
                {
                    int x = Math.Clamp(bx + r.Next(-1, 2), 0, W - 1), y = Math.Clamp(by + r.Next(-1, 2), 0, H - 1);
                    if (m.T[x, y] == Tl.Grass) m.T[x, y] = Tl.Debris;
                }
            }
            // points of interest the player walks between (all in the largest connected region)
            var any = Enumerable.Range(0, W * H).Select(i => new P(i % W, i / W)).Where(m.Pass).ToList();
            P seed = any[r.Next(any.Count)];
            var d = Nav.Bfs(m, seed);
            var reach = any.Where(p => d[p.X, p.Y] >= 0).ToList();
            for (int i = 0; i < 6; i++) m.Pois.Add(reach[r.Next(reach.Count)]);
            return m;
        }
    }

    public static class Nav
    {
        public static readonly P[] Moves = { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };

        public static int[,] Bfs(Map m, P src)
        {
            var d = new int[Map.W, Map.H];
            for (int x = 0; x < Map.W; x++) for (int y = 0; y < Map.H; y++) d[x, y] = -1;
            var q = new Queue<P>();
            d[src.X, src.Y] = 0; q.Enqueue(src);
            while (q.Count > 0)
            {
                P c = q.Dequeue();
                foreach (P mv in Moves)
                {
                    var n = new P(c.X + mv.X, c.Y + mv.Y);
                    if (m.Pass(n) && d[n.X, n.Y] < 0) { d[n.X, n.Y] = d[c.X, c.Y] + 1; q.Enqueue(n); }
                }
            }
            return d;
        }

        /// <summary>Cost-to-go to the target, where entering a tile costs by its type (the player's style).</summary>
        public static double[,] CostToGo(Map m, P target, bool style)
        {
            var d = new double[Map.W, Map.H];
            for (int x = 0; x < Map.W; x++) for (int y = 0; y < Map.H; y++) d[x, y] = double.MaxValue;
            var pq = new PriorityQueue<P, double>();
            d[target.X, target.Y] = 0; pq.Enqueue(target, 0);
            while (pq.TryDequeue(out P c, out double dc))
            {
                if (dc > d[c.X, c.Y]) continue;
                foreach (P mv in Moves)
                {
                    var n = new P(c.X + mv.X, c.Y + mv.Y);
                    if (!m.Pass(n)) continue;
                    double nd = dc + Enter(m, c, style);   // going n -> c costs entering c
                    if (nd < d[n.X, n.Y] - 1e-9) { d[n.X, n.Y] = nd; pq.Enqueue(n, nd); }
                }
            }
            return d;
        }

        /// <summary>Clearing a tile on the way costs about as much as this many steps (stop, the gesture, go on).</summary>
        public const double DebrisCost = 3.0;

        public static double Enter(Map m, P p, bool style) =>
            (!style ? 1.0 : m.T[p.X, p.Y] switch { Tl.Path => 1.0, Tl.Crop => 4.0, _ => 1.6 }) + (m.T[p.X, p.Y] == Tl.Debris ? DebrisCost : 0);

        /// <summary>Teacher: indices (0..3 = moves, 4 = stay) that are optimal from p.</summary>
        public static List<int> Best(Map m, double[,] ctg, P p, bool style, bool stayHere)
        {
            if (stayHere) return new List<int> { 4 };
            var best = new List<int>();
            for (int i = 0; i < 4; i++)
            {
                var n = new P(p.X + Moves[i].X, p.Y + Moves[i].Y);
                if (!m.Pass(n) || ctg[n.X, n.Y] == double.MaxValue) continue;
                if (Math.Abs(Enter(m, n, style) + ctg[n.X, n.Y] - ctg[p.X, p.Y]) < 1e-6) best.Add(i);
            }
            return best.Count > 0 ? best : new List<int> { 4 };
        }
    }

    // ---- the golem's senses -------------------------------------------------------------------
    public sealed class Walker
    {
        public P Pos;
        public int PrevMove = -1;
        public readonly Queue<P> Recent = new();
        public void Push(P p) { this.Recent.Enqueue(p); if (this.Recent.Count > 20) this.Recent.Dequeue(); }
    }

    public static class Senses
    {
        public const int F = 21;

        /// <summary>Shortest-path distances inside the vision window only (the golem's "eyes").</summary>
        public static int[,] Vision(Map m, P at, P target, int r, int? stopRange = null)
        {
            var d = new int[Map.W, Map.H];
            for (int x = 0; x < Map.W; x++) for (int y = 0; y < Map.H; y++) d[x, y] = -1;
            if (r <= 0) return d;
            bool InWin(P p) => Math.Abs(p.X - at.X) <= r && Math.Abs(p.Y - at.Y) <= r && m.Pass(p);
            var goals = new List<P>();
            bool targetInWindow = Math.Abs(target.X - at.X) <= r && Math.Abs(target.Y - at.Y) <= r;
            if (stopRange.HasValue && targetInWindow)
            {
                for (int y = at.Y - r; y <= at.Y + r; y++)
                for (int x = at.X - r; x <= at.X + r; x++)
                {
                    var p = new P(x, y);
                    if (InWin(p) && Math.Abs(x - target.X) + Math.Abs(y - target.Y) <= stopRange.Value)
                        goals.Add(p);
                }
            }
            else if (InWin(target)) goals.Add(target);
            else
            {
                int best = int.MaxValue;
                for (int x = at.X - r; x <= at.X + r; x++)
                    for (int y = at.Y - r; y <= at.Y + r; y++)
                    {
                        var p = new P(x, y);
                        bool border = Math.Abs(x - at.X) == r || Math.Abs(y - at.Y) == r;
                        if (!border || !InWin(p)) continue;
                        int md = Math.Abs(x - target.X) + Math.Abs(y - target.Y);
                        if (md < best) { best = md; goals.Clear(); }
                        if (md == best) goals.Add(p);
                    }
            }
            var q = new Queue<P>();
            foreach (P g in goals) { d[g.X, g.Y] = 0; q.Enqueue(g); }
            while (q.Count > 0)
            {
                P c = q.Dequeue();
                foreach (P mv in Nav.Moves)
                {
                    var n = new P(c.X + mv.X, c.Y + mv.Y);
                    if (InWin(n) && d[n.X, n.Y] < 0) { d[n.X, n.Y] = d[c.X, c.Y] + 1; q.Enqueue(n); }
                }
            }
            return d;
        }

        /// <summary>Candidates: legal moves (0..3) and stay (4), each with its feature vector.</summary>
        public static (List<int> idx, List<float[]> x) Build(Map m, Walker w, P target, int vision, int stopDist, int playerHeading, bool useStopRange = false)
        {
            var idx = new List<int>(); var xs = new List<float[]>();
            int[,] vd = Senses.Vision(m, w.Pos, target, vision, useStopRange ? stopDist : null);
            int dNow = Math.Abs(w.Pos.X - target.X) + Math.Abs(w.Pos.Y - target.Y);
            double tx = target.X - w.Pos.X, ty = target.Y - w.Pos.Y, tl = Math.Sqrt(tx * tx + ty * ty);
            for (int i = 0; i <= 4; i++)
            {
                P n = i < 4 ? new P(w.Pos.X + Nav.Moves[i].X, w.Pos.Y + Nav.Moves[i].Y) : w.Pos;
                if (i < 4 && !m.Pass(n)) continue;
                var f = new float[F];
                int mx = i < 4 ? Nav.Moves[i].X : 0, my = i < 4 ? Nav.Moves[i].Y : 0;
                f[0] = 1;
                f[1] = i == 4 ? 1 : 0;
                f[2] = mx; f[3] = my;
                f[4] = tl > 0 && i < 4 ? (float)((mx * tx + my * ty) / tl) : 0;
                f[5] = i < 4 ? (dNow - (Math.Abs(n.X - target.X) + Math.Abs(n.Y - target.Y))) : 0;
                f[6] = i < 4 && vd[w.Pos.X, w.Pos.Y] >= 0 && vd[n.X, n.Y] >= 0 ? vd[w.Pos.X, w.Pos.Y] - vd[n.X, n.Y] : 0;
                f[7] = vd[w.Pos.X, w.Pos.Y] >= 0 ? 1 : 0;
                f[8] = m.T[n.X, n.Y] == Tl.Path ? 1 : 0;
                f[9] = m.T[n.X, n.Y] == Tl.Crop ? 1 : 0;
                f[10] = m.T[n.X, n.Y] == Tl.Grass ? 1 : 0;
                f[11] = Math.Min(1f, w.Recent.Count(p => p == n) / 3f);
                f[12] = w.PrevMove >= 0 && i == w.PrevMove ? 1 : 0;
                f[13] = w.PrevMove >= 0 && i < 4 && i == (w.PrevMove + 2) % 4 ? 1 : 0;
                f[14] = dNow <= stopDist ? 1 : 0;
                f[15] = Math.Min(1f, dNow / 20f);
                int blocked = 0;
                foreach (P mv in Nav.Moves) if (!m.Pass(n.X + mv.X, n.Y + mv.Y)) blocked++;
                f[16] = blocked / 4f;
                f[17] = playerHeading >= 0 && i == playerHeading ? 1 : 0;
                f[18] = playerHeading >= 0 && i < 4 && i == (playerHeading + 2) % 4 ? 1 : 0;
                // what is there (2026-12-10): stepping here means clearing it first; and how much clearable debris is around
                f[19] = i < 4 && m.T[n.X, n.Y] == Tl.Debris ? 1 : 0;
                int litter = 0;
                foreach (P mv in Nav.Moves) { int ax = n.X + mv.X, ay = n.Y + mv.Y; if (m.In(ax, ay) && m.T[ax, ay] == Tl.Debris) litter++; }
                f[20] = litter / 4f;
                idx.Add(i); xs.Add(f);
            }
            return (idx, xs);
        }
    }

    // ---- the brain (same shape as the decision contract: per-candidate MLP + softmax) -------
    public sealed class Mlp
    {
        public readonly int F, H;
        private readonly float[] w1, b1, w2; private float b2;
        private readonly float[] gw1, gb1, gw2; private float gb2;
        private readonly float[] m, v; private int t;
        private readonly float[] h;
        public float Lr = 0.01f;
        public Mlp(int f, int hidden, int seed)
        {
            this.F = f; this.H = hidden; var r = new Random(seed);
            this.w1 = new float[hidden * f]; this.b1 = new float[hidden]; this.w2 = new float[hidden];
            this.gw1 = new float[hidden * f]; this.gb1 = new float[hidden]; this.gw2 = new float[hidden];
            float s1 = (float)Math.Sqrt(1.0 / f), s2 = (float)Math.Sqrt(1.0 / hidden);
            for (int i = 0; i < this.w1.Length; i++) this.w1[i] = (float)(r.NextDouble() * 2 - 1) * s1;
            for (int i = 0; i < this.w2.Length; i++) this.w2[i] = (float)(r.NextDouble() * 2 - 1) * s2;
            int n = this.w1.Length + this.b1.Length + this.w2.Length + 1;
            this.m = new float[n]; this.v = new float[n]; this.h = new float[hidden];
        }
        public Mlp Copy()
        {
            var c = new Mlp(this.F, this.H, 0);
            Array.Copy(this.w1, c.w1, this.w1.Length); Array.Copy(this.b1, c.b1, this.b1.Length);
            Array.Copy(this.w2, c.w2, this.w2.Length); c.b2 = this.b2; c.Lr = this.Lr; return c;
        }
        public float Score(float[] x)
        {
            float s = this.b2;
            for (int j = 0; j < this.H; j++)
            {
                float a = this.b1[j]; int o = j * this.F;
                for (int i = 0; i < this.F; i++) a += this.w1[o + i] * x[i];
                this.h[j] = MathF.Tanh(a); s += this.w2[j] * this.h[j];
            }
            return s;
        }
        public void Back(float[] x, float g)
        {
            this.Score(x); this.gb2 += g;
            for (int j = 0; j < this.H; j++)
            {
                this.gw2[j] += g * this.h[j];
                float gh = g * this.w2[j] * (1 - this.h[j] * this.h[j]);
                this.gb1[j] += gh; int o = j * this.F;
                for (int i = 0; i < this.F; i++) this.gw1[o + i] += gh * x[i];
            }
        }
        public void Step()
        {
            this.t++; const float b1m = 0.9f, b2m = 0.999f, eps = 1e-8f;
            float c1 = 1 - MathF.Pow(b1m, this.t), c2 = 1 - MathF.Pow(b2m, this.t); int k = 0;
            void Upd(float[] p, float[] gr)
            {
                for (int i = 0; i < p.Length; i++, k++)
                {
                    this.m[k] = b1m * this.m[k] + (1 - b1m) * gr[i];
                    this.v[k] = b2m * this.v[k] + (1 - b2m) * gr[i] * gr[i];
                    p[i] -= this.Lr * (this.m[k] / c1) / (MathF.Sqrt(this.v[k] / c2) + eps); gr[i] = 0;
                }
            }
            Upd(this.w1, this.gw1); Upd(this.b1, this.gb1); Upd(this.w2, this.gw2);
            this.m[k] = b1m * this.m[k] + (1 - b1m) * this.gb2; this.v[k] = b2m * this.v[k] + (1 - b2m) * this.gb2 * this.gb2;
            this.b2 -= this.Lr * (this.m[k] / c1) / (MathF.Sqrt(this.v[k] / c2) + eps); this.gb2 = 0;
        }
        public float[] Probs(List<float[]> xs, float temp)
        {
            var s = xs.Select(this.Score).ToArray(); float mx = s.Max();
            var p = s.Select(v => MathF.Exp((v - mx) / Math.Max(temp, 1e-3f))).ToArray(); float sum = p.Sum();
            for (int i = 0; i < p.Length; i++) p[i] /= sum; return p;
        }
    }

    public sealed record Sample(List<float[]> X, float[] Q);

    public static class Train
    {
        public static void Fit(Mlp net, List<Sample> data, int epochs, Random r)
        {
            var ord = Enumerable.Range(0, data.Count).ToArray();
            for (int e = 0; e < epochs; e++)
            {
                for (int i = ord.Length - 1; i > 0; i--) { int j = r.Next(i + 1); (ord[i], ord[j]) = (ord[j], ord[i]); }
                foreach (int k in ord)
                {
                    var s = data[k]; var p = net.Probs(s.X, 1f);
                    for (int i = 0; i < p.Length; i++) if (p[i] != s.Q[i]) net.Back(s.X[i], p[i] - s.Q[i]);
                    net.Step();
                }
            }
        }

        public static Sample Label(List<int> idx, List<float[]> xs, List<int> best)
        {
            var q = new float[idx.Count]; int hits = 0;
            for (int i = 0; i < idx.Count; i++) if (best.Contains(idx[i])) hits++;
            for (int i = 0; i < idx.Count; i++) if (best.Contains(idx[i])) q[i] = 1f / Math.Max(1, hits);
            if (hits == 0) q[idx.IndexOf(4)] = 1;   // only happens if every best move is illegal: stay
            return new Sample(xs, q);
        }
    }

    // ---- episodes -----------------------------------------------------------------------------
    public sealed class Stats
    {
        public int Eps, Ok, Steps, Opt, Agree, Dec, Reverse, PathSteps, CropSteps, MoveSteps;
        public double FollowDist; public int FollowTicks, Within3, Lost;
        public double Success => this.Eps == 0 ? 0 : 100.0 * this.Ok / this.Eps;
        public double Eff => this.Opt == 0 ? 0 : (double)this.Steps / this.Opt;
        public double AgreePct => this.Dec == 0 ? 0 : 100.0 * this.Agree / this.Dec;
        public double RevPct => this.MoveSteps == 0 ? 0 : 100.0 * this.Reverse / this.MoveSteps;
        public double PathPct => this.MoveSteps == 0 ? 0 : 100.0 * this.PathSteps / this.MoveSteps;
        public double CropPct => this.MoveSteps == 0 ? 0 : 100.0 * this.CropSteps / this.MoveSteps;
        public double FollowAvg => this.FollowTicks == 0 ? 0 : this.FollowDist / this.FollowTicks;
        public double Within3Pct => this.FollowTicks == 0 ? 0 : 100.0 * this.Within3 / this.FollowTicks;
    }

    public static class Run
    {
        public const float PlayTemp = 0.35f;   // same in-game choice temperature as the decision contract

        static int Pick(float[] p, Random r)
        {
            double u = r.NextDouble(), c = 0;
            for (int i = 0; i < p.Length; i++) { c += p[i]; if (u < c) return i; }
            return p.Length - 1;
        }

        static void StepWalker(Walker w, int move)
        {
            if (move < 4) { w.Pos = new P(w.Pos.X + Nav.Moves[move].X, w.Pos.Y + Nav.Moves[move].Y); w.PrevMove = move; }
            w.Push(w.Pos);
        }

        /// <summary>Go from s to g. net == null: the teacher walks (and data is recorded).</summary>
        public static void Navigate(Map m, P s, P g, Mlp net, bool style, int vision, Random r, Stats st, List<Sample> rec, Func<Map, P, P, List<int>> labeller)
        {
            var ctg = Nav.CostToGo(m, g, style);
            int opt = Nav.Bfs(m, s)[g.X, g.Y];
            if (opt <= 0) return;
            var w = new Walker { Pos = s }; w.Push(s);
            int budget = 3 * opt + 10, steps = 0; bool ok = false;
            while (steps < budget)
            {
                if (w.Pos == g) { ok = true; break; }
                var (idx, xs) = Senses.Build(m, w, g, vision, 0, -1);
                var best = Nav.Best(m, ctg, w.Pos, style, false);
                if (rec != null) rec.Add(Train.Label(idx, xs, labeller?.Invoke(m, w.Pos, g) ?? best));
                int k = net == null ? idx.IndexOf(best[r.Next(best.Count)]) : Pick(net.Probs(xs, PlayTemp), r);
                int move = idx[k];
                st.Dec++; if (best.Contains(move)) st.Agree++;
                if (move < 4)
                {
                    st.MoveSteps++;
                    if (w.PrevMove >= 0 && move == (w.PrevMove + 2) % 4) st.Reverse++;
                }
                StepWalker(w, move); steps++;
                if (move < 4) { if (m.T[w.Pos.X, w.Pos.Y] == Tl.Path) st.PathSteps++; if (m.T[w.Pos.X, w.Pos.Y] == Tl.Crop) st.CropSteps++; }
            }
            st.Eps++;
            if (ok) { st.Ok++; st.Steps += steps; st.Opt += opt; }
        }

        /// <summary>The player walks between points of interest (style costs); the golem follows.</summary>
        public static void Follow(Map m, Mlp net, int vision, Random r, Stats st, List<Sample> rec, int ticks = 260)
        {
            P player = m.Pois[0];
            var w = new Walker { Pos = player }; w.Push(player);
            int poi = 1, wait = 0, heading = -1;
            double[,] pctg = Nav.CostToGo(m, m.Pois[poi], true);
            for (int t = 0; t < ticks; t++)
            {
                // the player moves (pauses 15 ticks at each point of interest)
                if (wait > 0) { wait--; heading = -1; }
                else if (player == m.Pois[poi]) { wait = 15; poi = (poi + 1) % m.Pois.Count; pctg = Nav.CostToGo(m, m.Pois[poi], true); }
                else
                {
                    var b = Nav.Best(m, pctg, player, true, false);
                    if (b[0] < 4) { heading = b[0]; player = new P(player.X + Nav.Moves[heading].X, player.Y + Nav.Moves[heading].Y); }
                }
                // the golem: stay within 2 tiles of the player
                int dist = Math.Abs(w.Pos.X - player.X) + Math.Abs(w.Pos.Y - player.Y);
                var ctg = Nav.CostToGo(m, player, false);
                var best = Nav.Best(m, ctg, w.Pos, false, dist <= 2);
                var (idx, xs) = Senses.Build(m, w, player, vision, 2, heading);
                if (rec != null) rec.Add(Train.Label(idx, xs, best));
                int k = net == null ? idx.IndexOf(best[r.Next(best.Count)]) : Pick(net.Probs(xs, PlayTemp), r);
                int move = idx[k];
                st.Dec++; if (best.Contains(move)) st.Agree++;
                if (move < 4) { st.MoveSteps++; if (w.PrevMove >= 0 && move == (w.PrevMove + 2) % 4) st.Reverse++; }
                StepWalker(w, move);
                int d2 = Nav.Bfs(m, w.Pos)[player.X, player.Y];
                if (d2 < 0) d2 = 99;
                st.FollowTicks++; st.FollowDist += d2; if (d2 <= 3) st.Within3++; if (d2 > 8) st.Lost++;
            }
        }
    }

    public static class Program
    {
        const int Trials = 5, NavEps = 40, FollowEps = 3, Vision = 4;

        static (P s, P g) Pair(Map m, Random r)
        {
            var pass = Enumerable.Range(0, Map.W * Map.H).Select(i => new P(i % Map.W, i / Map.W)).Where(m.Pass).ToList();
            for (int k = 0; k < 200; k++)
            {
                P s = pass[r.Next(pass.Count)], g = pass[r.Next(pass.Count)];
                int d = Nav.Bfs(m, s)[g.X, g.Y];
                if (d >= 10 && d <= 30) return (s, g);
            }
            return (pass[0], pass[0]);
        }

        /// <summary>Factory pre-training: K labelled steps from a generic walker (no style), optionally with DAgger.</summary>
        internal static Mlp Factory(int k, bool dagger, int vision, int seed)
        {
            var net = new Mlp(Senses.F, 16, seed);
            if (k == 0) return net;
            var r = new Random(seed + 1);
            var data = new List<Sample>();
            int half = dagger ? k / 2 : k;
            while (data.Count < half)
            {
                var m = Map.Gen(r);
                if (r.NextDouble() < 0.6) { var (s, g) = Pair(m, r); Run.Navigate(m, s, g, null, false, vision, r, new Stats(), data, null); }
                else Run.Follow(m, null, vision, r, new Stats(), data, 120);
            }
            data = data.Take(half).ToList();
            Train.Fit(net, data, 6, r);
            if (dagger)
            {
                // the student walks; the teacher labels where the student actually is
                var agg = new List<Sample>(data);
                while (agg.Count < k)
                {
                    var m = Map.Gen(r);
                    if (r.NextDouble() < 0.6) { var (s, g) = Pair(m, r); Run.Navigate(m, s, g, net, false, vision, r, new Stats(), agg, null); }
                    else Run.Follow(m, net, vision, r, new Stats(), agg, 120);
                }
                Train.Fit(net, agg.Take(k).ToList(), 6, r);
            }
            return net;
        }

        static (Stats nav, Stats fol) Eval(Func<int, Mlp> make, int vision, double clutter = 1.0, bool style = false)
        {
            var nav = new Stats(); var fol = new Stats();
            for (int t = 0; t < Trials; t++)
            {
                Mlp net = make(t);
                var r = new Random(4000 + t);
                for (int e = 0; e < NavEps; e++) { var m = Map.Gen(r, clutter); var (s, g) = Pair(m, r); Run.Navigate(m, s, g, net, style, vision, r, nav, null, null); }
                for (int e = 0; e < FollowEps; e++) Run.Follow(Map.Gen(r, clutter), net, vision, r, fol, null);
            }
            return (nav, fol);
        }

        static string Line(Stats n, Stats f) =>
            $"chega {n.Success,5:0.0}% | passos x{n.Eff:0.00} | segue a regra {n.AgreePct,5:0.0}% | volta atrás {n.RevPct,4:0.0}% || seguir: dist média {f.FollowAvg:0.0} | ≤3 tiles {f.Within3Pct,5:0.0}% | perdido {100.0 * f.Lost / Math.Max(1, f.FollowTicks),4:0.0}%";

        public static void Main()
        {
            var total = Stopwatch.StartNew();
            Console.WriteLine("Golemancy walk spike - learned walking and following (seeded)\n");

            Console.WriteLine("E1/E2 - factory pre-training size K (labelled steps), vision radius 4");
            foreach (bool dagger in new[] { false, true })
                foreach (int k in new[] { 0, 20, 40, 60, 100, 300, 1000, 3000, 10000 })
                {
                    if (k == 0 && dagger) continue;
                    var (n, f) = Eval(t => Factory(k, dagger, Vision, 10 + t), Vision);
                    Console.WriteLine($"  {(dagger ? "BC+DAgger" : "BC       ")} K={k,5}: {Line(n, f)}");
                }

            Console.WriteLine("\nE3 - vision radius (sensor range, could scale with tier), K=3000 DAgger, cluttered maps with 3 fences");
            foreach (int vr in new[] { 0, 2, 4, 8 })
            {
                var (n, f) = Eval(t => Factory(3000, true, vr, 10 + t), vr, 1.6);
                Console.WriteLine($"  R={vr}: {Line(n, f)}");
            }

            Console.WriteLine("\nE4 - learning the player's way of walking (prefers paths, avoids crops), on the player's farm");
            foreach (int ksmall in new[] { 300, 1000 })
                foreach (int demo in new[] { 0, 200, 600, 2000 })
                {
                    var golem = new Stats(); var player = new Stats();
                    for (int t = 0; t < Trials; t++)
                    {
                        var r = new Random(700 + t);
                        var farm = Map.Gen(r);
                        Mlp net = Factory(ksmall, true, Vision, 10 + t);
                        var demos = new List<Sample>();
                        while (demos.Count < demo)
                        {
                            var (s, g) = Pair(farm, r);
                            Run.Navigate(farm, s, g, null, true, Vision, r, new Stats(), demos, null);
                        }
                        if (demo > 0) Train.Fit(net, demos.Take(demo).ToList(), 6, r);
                        var er = new Random(900 + t);
                        for (int e = 0; e < NavEps; e++)
                        {
                            var (s, g) = Pair(farm, er);
                            Run.Navigate(farm, s, g, net, true, Vision, er, golem, null, null);
                            Run.Navigate(farm, s, g, null, true, Vision, new Random(e), player, null, null);
                        }
                    }
                    Console.WriteLine($"  factory K={ksmall,4} + {demo,4} player steps: golem on path {golem.PathPct,5:0.0}% / crops {golem.CropPct,4:0.0}% (player {player.PathPct,5:0.0}% / {player.CropPct,4:0.0}%) | chega {golem.Success,5:0.0}% | passos x{golem.Eff:0.00} | segue o jogador {golem.AgreePct,5:0.0}%");
                }

            Console.WriteLine("\nE5 - cost");
            {
                var r = new Random(1); var m = Map.Gen(r); var net = Factory(1000, true, Vision, 3);
                var w = new Walker { Pos = m.Pois[0] }; w.Push(w.Pos);
                int reps = 5000; var sw = Stopwatch.StartNew();
                for (int i = 0; i < reps; i++) { var (_, xs) = Senses.Build(m, w, m.Pois[1], Vision, 0, -1); net.Probs(xs, Run.PlayTemp); }
                sw.Stop();
                Console.WriteLine($"  one step decision (senses + 5 candidates, vision 4): {1000.0 * sw.Elapsed.TotalMilliseconds / reps:0.0} us");
                sw.Restart(); var f8 = Factory(3000, true, Vision, 5); sw.Stop();
                Console.WriteLine($"  factory pre-training K=3000 with DAgger (offline, once): {sw.Elapsed.TotalMilliseconds:0} ms");
            }
            Console.WriteLine($"\nTotal run: {total.Elapsed.TotalSeconds:0.0} s");
        }
    }
}
