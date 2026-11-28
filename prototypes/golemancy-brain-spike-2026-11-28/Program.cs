// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a small MLP that scores legal candidate actions over hand-crafted features learn the
// player's watering style from a few demonstration days, offline through IWorldView, within a
// night-time training budget?
// Date: 2026-11-28
//
// Offline harness: a grid farm behind IWorldView, three scripted "players" (styles), a hard-rule mask,
// a feature extractor with reserved tier slots, an MLP scorer + softmax, behaviour cloning, and a
// light REINFORCE practice regularised by the demonstrations. Everything is seeded and deterministic.
using System.Diagnostics;

namespace GolemancyBrainSpike
{
    public enum Tile { Grass, Soil, Water, Blocked }
    public enum Kind { Water, Refill, Wait }
    public enum Style { Nearest, Reading, Serpentine }
    public readonly record struct P(int X, int Y);
    public sealed record Cand(Kind Kind, P Target, int Dist);

    /// <summary>What the brain may ask about the world. The Stardew adapter implements the same interface.</summary>
    public interface IWorldView
    {
        int Width { get; }
        int Height { get; }
        Tile TileAt(P p);
        bool HasCrop(P p);
        bool IsWet(P p);
        bool InArea(P p);
        P Golem { get; }
        int Water { get; }
        int WaterCap { get; }
        P? LastWatered { get; }
        /// <summary>Walking distance from the golem, or -1 when unreachable.</summary>
        int Distance(P to);
    }

    public sealed class Grid : IWorldView
    {
        public int Width { get; }
        public int Height { get; }
        public readonly Tile[,] T;
        public readonly bool[,] Crop, Wet, Area;
        public P Golem { get; set; }
        public int Water { get; set; }
        public int WaterCap { get; } = 8;   // stone golem: small reserve
        public P? LastWatered { get; set; }
        private int[,] dist;
        private bool distValid;

        public Grid(int w, int h)
        {
            this.Width = w; this.Height = h;
            this.T = new Tile[w, h]; this.Crop = new bool[w, h]; this.Wet = new bool[w, h]; this.Area = new bool[w, h];
        }

        public bool In(P p) => p.X >= 0 && p.Y >= 0 && p.X < this.Width && p.Y < this.Height;
        public bool Walkable(P p) => this.In(p) && (this.T[p.X, p.Y] == Tile.Grass || this.T[p.X, p.Y] == Tile.Soil);
        public Tile TileAt(P p) => this.T[p.X, p.Y];
        public bool HasCrop(P p) => this.Crop[p.X, p.Y];
        public bool IsWet(P p) => this.Wet[p.X, p.Y];
        public bool InArea(P p) => this.Area[p.X, p.Y];
        public void Invalidate() => this.distValid = false;

        public int Distance(P to)
        {
            if (!this.distValid)
            {
                this.dist ??= new int[this.Width, this.Height];
                for (int x = 0; x < this.Width; x++) for (int y = 0; y < this.Height; y++) this.dist[x, y] = -1;
                var q = new Queue<P>();
                this.dist[this.Golem.X, this.Golem.Y] = 0;
                q.Enqueue(this.Golem);
                while (q.Count > 0)
                {
                    P c = q.Dequeue();
                    foreach (P n in Neighbours(c))
                        if (this.Walkable(n) && this.dist[n.X, n.Y] < 0)
                        {
                            this.dist[n.X, n.Y] = this.dist[c.X, c.Y] + 1;
                            q.Enqueue(n);
                        }
                }
                this.distValid = true;
            }
            return this.In(to) ? this.dist[to.X, to.Y] : -1;
        }

        public static IEnumerable<P> Neighbours(P c)
        {
            yield return new P(c.X + 1, c.Y); yield return new P(c.X - 1, c.Y);
            yield return new P(c.X, c.Y + 1); yield return new P(c.X, c.Y - 1);
        }

        public Grid Clone()
        {
            var g = new Grid(this.Width, this.Height) { Golem = this.Golem, Water = this.Water, LastWatered = this.LastWatered };
            Array.Copy(this.T, g.T, this.T.Length); Array.Copy(this.Crop, g.Crop, this.Crop.Length);
            Array.Copy(this.Wet, g.Wet, this.Wet.Length); Array.Copy(this.Area, g.Area, this.Area.Length);
            return g;
        }

        /// <summary>A farm: geometry only (soil, crops, area, pond, obstacles).</summary>
        public static Grid NewFarm(Random r)
        {
            var g = new Grid(16, 12);
            int aw = r.Next(4, 8), ah = r.Next(3, 6);
            int ax = r.Next(1, g.Width - aw - 1), ay = r.Next(1, g.Height - ah - 1);
            for (int x = ax; x < ax + aw; x++)
                for (int y = ay; y < ay + ah; y++)
                {
                    g.Area[x, y] = true;
                    g.T[x, y] = Tile.Soil;
                    g.Crop[x, y] = r.NextDouble() < 0.85;
                }
            // pond 2x2 outside the area
            for (int tries = 0; tries < 100; tries++)
            {
                int px = r.Next(0, g.Width - 1), py = r.Next(0, g.Height - 1);
                bool clash = false;
                for (int dx = -1; dx <= 2; dx++) for (int dy = -1; dy <= 2; dy++)
                {
                    var p = new P(px + dx, py + dy);
                    if (g.In(p) && g.Area[p.X, p.Y]) clash = true;
                }
                if (clash) continue;
                for (int dx = 0; dx < 2; dx++) for (int dy = 0; dy < 2; dy++) g.T[px + dx, py + dy] = Tile.Water;
                break;
            }
            // scattered obstacles, some inside the area (a rock in the field)
            for (int i = 0; i < 10; i++)
            {
                int x = r.Next(g.Width), y = r.Next(g.Height);
                if (g.T[x, y] == Tile.Grass || (g.Area[x, y] && r.NextDouble() < 0.3))
                {
                    g.T[x, y] = Tile.Blocked;
                    g.Crop[x, y] = false;
                }
            }
            return g;
        }

        /// <summary>A new day on the same farm: crops partly wet already, golem somewhere, some water left.</summary>
        public Grid NewDay(Random r)
        {
            Grid g = this.Clone();
            for (int x = 0; x < g.Width; x++)
                for (int y = 0; y < g.Height; y++)
                    g.Wet[x, y] = g.Crop[x, y] && r.NextDouble() < 0.2;
            do g.Golem = new P(r.Next(g.Width), r.Next(g.Height)); while (!g.Walkable(g.Golem));
            g.Water = r.Next(0, g.WaterCap + 1);
            g.LastWatered = null;
            g.Invalidate();
            return g;
        }
    }

    // ---- rules: mask, candidates, teachers ----------------------------------------------------
    public static class Rules
    {
        /// <summary>Legal candidates after the hard-rule mask (reachable, has water, can refill).</summary>
        public static List<Cand> Candidates(Grid g)
        {
            var list = new List<Cand>();
            if (g.Water > 0)
                for (int x = 0; x < g.Width; x++)
                    for (int y = 0; y < g.Height; y++)
                    {
                        var p = new P(x, y);
                        if (!g.Area[x, y] || !g.Crop[x, y]) continue;
                        int d = g.Distance(p);
                        if (d >= 0) list.Add(new Cand(Kind.Water, p, d));   // wet tiles stay legal: the brain must learn
                    }
            if (g.Water < g.WaterCap)
            {
                Cand best = null;
                for (int x = 0; x < g.Width; x++)
                    for (int y = 0; y < g.Height; y++)
                    {
                        var p = new P(x, y);
                        if (!g.Walkable(p) || !Grid.Neighbours(p).Any(n => g.In(n) && g.T[n.X, n.Y] == Tile.Water)) continue;
                        int d = g.Distance(p);
                        if (d >= 0 && (best == null || d < best.Dist)) best = new Cand(Kind.Refill, p, d);
                    }
                if (best != null) list.Add(best);
            }
            list.Add(new Cand(Kind.Wait, g.Golem, 0));
            return list;
        }

        public static int ReachableDry(Grid g)
        {
            int n = 0;
            for (int x = 0; x < g.Width; x++)
                for (int y = 0; y < g.Height; y++)
                    if (g.Area[x, y] && g.Crop[x, y] && !g.Wet[x, y] && g.Distance(new P(x, y)) >= 0) n++;
            return n;
        }

        /// <summary>Teacher: the set of candidate indices this style considers best (ties allowed).</summary>
        public static List<int> TeacherBest(Grid g, List<Cand> c, Style s)
        {
            var dry = Enumerable.Range(0, c.Count).Where(i => c[i].Kind == Kind.Water && !g.Wet[c[i].Target.X, c[i].Target.Y]).ToList();
            int refill = c.FindIndex(x => x.Kind == Kind.Refill);
            int wait = c.FindIndex(x => x.Kind == Kind.Wait);
            bool dryExists = ReachableDry(g) > 0;
            if (!dryExists) return new List<int> { wait };
            if (g.Water == 0) return new List<int> { refill >= 0 ? refill : wait };
            if (dry.Count == 0) return new List<int> { wait };

            Func<int, (int, int)> key = s switch
            {
                Style.Nearest => i => (c[i].Dist, 0),
                Style.Reading => i => (c[i].Target.Y, c[i].Target.X),
                _ => i =>
                {
                    // serpentine: finish the row you are in, nearest end first; otherwise nearest
                    if (g.LastWatered is P last && c[i].Target.Y == last.Y)
                        return (0, Math.Abs(c[i].Target.X - last.X));
                    return (1, c[i].Dist);
                },
            };
            var best = dry.Select(key).Min();
            return dry.Where(i => key(i) == best).ToList();
        }

        public static void Apply(Grid g, Cand c, out int steps, out bool dryWatered, out bool wetWasted)
        {
            steps = c.Dist + 1; dryWatered = false; wetWasted = false;
            switch (c.Kind)
            {
                case Kind.Water:
                    g.Golem = c.Target;
                    g.Water--;
                    if (g.Wet[c.Target.X, c.Target.Y]) wetWasted = true; else { g.Wet[c.Target.X, c.Target.Y] = true; dryWatered = true; }
                    g.LastWatered = c.Target;
                    break;
                case Kind.Refill:
                    g.Golem = c.Target;
                    g.Water = g.WaterCap;
                    break;
                case Kind.Wait:
                    steps = 1;
                    break;
            }
            g.Invalidate();
        }
    }

    // ---- features -----------------------------------------------------------------------------
    public static class Features
    {
        public const int Used = 21;
        public const int Reserved = 8;       // tier slots kept at zero (copper/iron/... features later)
        public const int Count = Used + Reserved;

        public static List<float[]> Extract(IWorldView w, List<Cand> c)
        {
            var dry = c.Where(x => x.Kind == Kind.Water && !w.IsWet(x.Target)).ToList();
            int nDry = dry.Count;
            int minDry = nDry > 0 ? dry.Min(x => x.Dist) : 0;
            var distRank = dry.Select(x => x.Dist).Distinct().OrderBy(d => d).ToList();
            var yRank = dry.Select(x => x.Target.Y).Distinct().OrderBy(y => y).ToList();
            int crops = c.Count(x => x.Kind == Kind.Water);
            var waterTiles = new List<P>();
            for (int x = 0; x < w.Width; x++) for (int y = 0; y < w.Height; y++) if (w.TileAt(new P(x, y)) == Tile.Water) waterTiles.Add(new P(x, y));

            var outList = new List<float[]>(c.Count);
            foreach (Cand k in c)
            {
                var f = new float[Count];
                bool isDry = k.Kind == Kind.Water && !w.IsWet(k.Target);
                f[0] = 1f;
                f[1] = k.Kind == Kind.Water ? 1 : 0;
                f[2] = k.Kind == Kind.Refill ? 1 : 0;
                f[3] = k.Kind == Kind.Wait ? 1 : 0;
                f[4] = isDry ? 1 : 0;
                f[5] = k.Kind == Kind.Water && !isDry ? 1 : 0;
                f[6] = k.Dist / 20f;
                f[7] = isDry && k.Dist == minDry ? 1 : 0;
                f[8] = isDry ? distRank.IndexOf(k.Dist) / (float)Math.Max(1, distRank.Count - 1) : 0;
                f[9] = w.Water / (float)w.WaterCap;
                f[10] = w.Water == 0 ? 1 : 0;
                f[11] = w.Water == w.WaterCap ? 1 : 0;
                f[12] = crops > 0 ? nDry / (float)crops : 0;
                f[13] = nDry > 0 ? 1 : 0;
                f[14] = (k.Target.Y - w.Golem.Y) / 10f;
                f[15] = (k.Target.X - w.Golem.X) / 10f;
                if (w.LastWatered is P last)
                {
                    f[16] = (Math.Abs(k.Target.X - last.X) + Math.Abs(k.Target.Y - last.Y)) / 20f;
                    f[17] = isDry && k.Target.Y == last.Y ? 1 : 0;
                }
                if (isDry)
                {
                    f[18] = yRank.IndexOf(k.Target.Y) / (float)Math.Max(1, yRank.Count - 1);
                    var row = dry.Where(x => x.Target.Y == k.Target.Y).Select(x => x.Target.X).OrderBy(x => x).ToList();
                    f[19] = row.IndexOf(k.Target.X) / (float)Math.Max(1, row.Count - 1);
                }
                f[20] = waterTiles.Count == 0 ? 1 : waterTiles.Min(p => Math.Abs(p.X - k.Target.X) + Math.Abs(p.Y - k.Target.Y)) / 20f;
                outList.Add(f);
            }
            return outList;
        }
    }

    // ---- the brain ----------------------------------------------------------------------------
    public sealed class Mlp
    {
        public readonly int F, H;
        private readonly float[] w1, b1, w2; private float b2;
        private readonly float[] gw1, gb1, gw2; private float gb2;
        private readonly float[] m, v; private int t;
        private readonly float[] h;
        public float Lr = 0.005f;

        public Mlp(int f, int hidden, int seed)
        {
            this.F = f; this.H = hidden;
            var r = new Random(seed);
            this.w1 = new float[hidden * f]; this.b1 = new float[hidden]; this.w2 = new float[hidden];
            this.gw1 = new float[hidden * f]; this.gb1 = new float[hidden]; this.gw2 = new float[hidden];
            float s1 = (float)Math.Sqrt(1.0 / f), s2 = (float)Math.Sqrt(1.0 / hidden);
            for (int i = 0; i < this.w1.Length; i++) this.w1[i] = (float)(r.NextDouble() * 2 - 1) * s1;
            for (int i = 0; i < this.w2.Length; i++) this.w2[i] = (float)(r.NextDouble() * 2 - 1) * s2;
            int n = this.w1.Length + this.b1.Length + this.w2.Length + 1;
            this.m = new float[n]; this.v = new float[n];
            this.h = new float[hidden];
        }

        public Mlp Copy()
        {
            var c = new Mlp(this.F, this.H, 0);
            Array.Copy(this.w1, c.w1, this.w1.Length); Array.Copy(this.b1, c.b1, this.b1.Length);
            Array.Copy(this.w2, c.w2, this.w2.Length); c.b2 = this.b2; c.Lr = this.Lr;
            return c;
        }

        public float Score(float[] x)
        {
            float s = this.b2;
            for (int j = 0; j < this.H; j++)
            {
                float a = this.b1[j];
                int o = j * this.F;
                for (int i = 0; i < this.F; i++) a += this.w1[o + i] * x[i];
                this.h[j] = MathF.Tanh(a);
                s += this.w2[j] * this.h[j];
            }
            return s;
        }

        /// <summary>Accumulate dLoss/dScore * dScore/dParams for one candidate.</summary>
        public void Back(float[] x, float g)
        {
            this.Score(x); // refresh hidden activations for this input
            this.gb2 += g;
            for (int j = 0; j < this.H; j++)
            {
                this.gw2[j] += g * this.h[j];
                float gh = g * this.w2[j] * (1 - this.h[j] * this.h[j]);
                this.gb1[j] += gh;
                int o = j * this.F;
                for (int i = 0; i < this.F; i++) this.gw1[o + i] += gh * x[i];
            }
        }

        public void Step()
        {
            this.t++;
            const float b1m = 0.9f, b2m = 0.999f, eps = 1e-8f;
            float c1 = 1 - MathF.Pow(b1m, this.t), c2 = 1 - MathF.Pow(b2m, this.t);
            int k = 0;
            void Upd(float[] p, float[] gr)
            {
                for (int i = 0; i < p.Length; i++, k++)
                {
                    this.m[k] = b1m * this.m[k] + (1 - b1m) * gr[i];
                    this.v[k] = b2m * this.v[k] + (1 - b2m) * gr[i] * gr[i];
                    p[i] -= this.Lr * (this.m[k] / c1) / (MathF.Sqrt(this.v[k] / c2) + eps);
                    gr[i] = 0;
                }
            }
            Upd(this.w1, this.gw1); Upd(this.b1, this.gb1); Upd(this.w2, this.gw2);
            this.m[k] = b1m * this.m[k] + (1 - b1m) * this.gb2;
            this.v[k] = b2m * this.v[k] + (1 - b2m) * this.gb2 * this.gb2;
            this.b2 -= this.Lr * (this.m[k] / c1) / (MathF.Sqrt(this.v[k] / c2) + eps);
            this.gb2 = 0;
        }

        public float[] Probs(List<float[]> xs, out float[] scores)
        {
            scores = xs.Select(this.Score).ToArray();
            float mx = scores.Max();
            var p = scores.Select(s => MathF.Exp(s - mx)).ToArray();
            float sum = p.Sum();
            for (int i = 0; i < p.Length; i++) p[i] /= sum;
            return p;
        }
    }

    /// <summary>One labelled decision: the candidates' features and the teacher's (tie-aware) target.</summary>
    public sealed record Demo(List<float[]> X, float[] Q);

    public static class Learn
    {
        /// <summary>Record a demonstration day. With noise, the player sometimes waters a random dry tile
        /// instead of following their style, and the label is what they actually did.</summary>
        public static List<Demo> Record(Grid day, Style s, out int steps, double noise = 0, Random nr = null)
        {
            var demos = new List<Demo>();
            Grid g = day.Clone();
            steps = 0;
            for (int n = 0; n < 120; n++)
            {
                var c = Rules.Candidates(g);
                var best = Rules.TeacherBest(g, c, s);
                var q = new float[c.Count];
                var dry = Enumerable.Range(0, c.Count).Where(i => c[i].Kind == Kind.Water && !g.Wet[c[i].Target.X, c[i].Target.Y]).ToList();
                if (nr != null && dry.Count > 1 && c[best[0]].Kind == Kind.Water && nr.NextDouble() < noise)
                    best = new List<int> { dry[nr.Next(dry.Count)] };
                foreach (int i in best) q[i] = 1f / best.Count;
                demos.Add(new Demo(Features.Extract(g, c), q));
                Cand pick = c[best[0]];
                Rules.Apply(g, pick, out int st, out _, out _);
                steps += st;
                if (pick.Kind == Kind.Wait) break;
            }
            return demos;
        }

        /// <summary>Behaviour cloning: cross-entropy to the teacher's target, one decision per update.</summary>
        public static void Clone(Mlp net, List<Demo> demos, int epochs, Random r)
        {
            var order = Enumerable.Range(0, demos.Count).ToArray();
            for (int e = 0; e < epochs; e++)
            {
                Shuffle(order, r);
                foreach (int k in order)
                {
                    Demo d = demos[k];
                    float[] p = net.Probs(d.X, out _);
                    for (int i = 0; i < p.Length; i++)
                        if (p[i] - d.Q[i] != 0) net.Back(d.X[i], p[i] - d.Q[i]);
                    net.Step();
                }
            }
        }

        /// <summary>One practice day: sample from the policy, dense reward, REINFORCE with a mean baseline.</summary>
        public static void Practice(Mlp net, Grid day, Random r)
        {
            Grid g = day.Clone();
            var traj = new List<(List<float[]> X, float[] P, int A, float R)>();
            for (int n = 0; n < 80; n++)
            {
                var c = Rules.Candidates(g);
                var x = Features.Extract(g, c);
                float[] p = net.Probs(x, out _);
                int a = Sample(p, r);
                bool workLeft = Rules.ReachableDry(g) > 0;
                Rules.Apply(g, c[a], out int steps, out bool dryW, out bool wetW);
                float rew = -0.02f * steps + (dryW ? 1f : 0) + (wetW ? -1f : 0);
                if (c[a].Kind == Kind.Wait) rew += workLeft ? -2f : 0.5f;
                traj.Add((x, p, a, rew));
                if (c[a].Kind == Kind.Wait) break;
            }
            var ret = new float[traj.Count];
            float acc = 0;
            for (int i = traj.Count - 1; i >= 0; i--) { acc = traj[i].R + 0.95f * acc; ret[i] = acc; }
            float baseline = ret.Average();
            for (int t = 0; t < traj.Count; t++)
            {
                float adv = ret[t] - baseline;
                var (x, p, a, _) = traj[t];
                for (int i = 0; i < p.Length; i++)
                    net.Back(x[i], -adv * ((i == a ? 1 : 0) - p[i]) * 0.1f);
            }
            net.Step();
        }

        private static int Sample(float[] p, Random r)
        {
            double u = r.NextDouble(), c = 0;
            for (int i = 0; i < p.Length; i++) { c += p[i]; if (u <= c) return i; }
            return p.Length - 1;
        }

        public static void Shuffle(int[] a, Random r)
        {
            for (int i = a.Length - 1; i > 0; i--) { int j = r.Next(i + 1); (a[i], a[j]) = (a[j], a[i]); }
        }
    }

    // ---- evaluation ---------------------------------------------------------------------------
    public sealed class Score
    {
        public int Decisions, Agree, DryStart, DryWatered, WetWasted, IdleWithWork, Days, Steps, TeacherSteps;
        public double AgreePct => this.Decisions == 0 ? 0 : 100.0 * this.Agree / this.Decisions;
        public double DonePct => this.DryStart == 0 ? 100 : 100.0 * this.DryWatered / this.DryStart;
        public double StepRatio => this.TeacherSteps == 0 ? 0 : (double)this.Steps / this.TeacherSteps;
        public void Add(Score o)
        {
            this.Decisions += o.Decisions; this.Agree += o.Agree; this.DryStart += o.DryStart; this.DryWatered += o.DryWatered;
            this.WetWasted += o.WetWasted; this.IdleWithWork += o.IdleWithWork; this.Days += o.Days; this.Steps += o.Steps; this.TeacherSteps += o.TeacherSteps;
        }
    }

    public static class Eval
    {
        public static Score Day(Mlp net, Grid day, Style s)
        {
            var sc = new Score { Days = 1 };
            Grid g = day.Clone();
            sc.DryStart = Rules.ReachableDry(g);
            Learn.Record(day, s, out sc.TeacherSteps);
            for (int n = 0; n < 80; n++)
            {
                var c = Rules.Candidates(g);
                var best = Rules.TeacherBest(g, c, s);
                float[] p = net.Probs(Features.Extract(g, c), out _);
                int a = Array.IndexOf(p, p.Max());
                sc.Decisions++;
                if (best.Contains(a)) sc.Agree++;
                bool workLeft = Rules.ReachableDry(g) > 0;
                Rules.Apply(g, c[a], out int steps, out bool dryW, out bool wetW);
                sc.Steps += steps;
                if (dryW) sc.DryWatered++;
                if (wetW) sc.WetWasted++;
                if (c[a].Kind == Kind.Wait) { if (workLeft) sc.IdleWithWork++; break; }
            }
            return sc;
        }
    }

    // ---- experiments --------------------------------------------------------------------------
    public static class Program
    {
        private const int Trials = 5;          // independent farms / seeds per cell
        private const int EvalDays = 30;
        private const int Epochs = 30;

        public static void Main()
        {
            var total = Stopwatch.StartNew();
            Console.WriteLine("Golemancy brain spike - offline harness (seeded)\n");

            // starter brain: pretrained on the Nearest style over many random farms
            var sw = Stopwatch.StartNew();
            Starter();
            sw.Stop();
            Console.WriteLine($"Starter brain: 300 random farms (style Nearest), recorded + trained offline in {sw.ElapsedMilliseconds} ms\n");

            Console.WriteLine("E1/E2 - imitation after k demonstration days on the player's farm");
            Console.WriteLine("cols: agree% same-farm | agree% new-farms | done% | wet-wasted/day | idle-with-work/day | steps vs teacher");
            foreach (Style style in Enum.GetValues<Style>())
                foreach (bool fromStarter in new[] { false, true })
                    foreach (int k in new[] { 0, 1, 2, 3, 5 })
                    {
                        if (k == 0 && !fromStarter) continue;
                        var (same, fresh, _) = Run(style, k, fromStarter, practiceNights: 0);
                        Console.WriteLine($"  {style,-10} {(fromStarter ? "starter" : "scratch"),-7} k={k}: " +
                            $"{same.AgreePct,5:0.0} | {fresh.AgreePct,5:0.0} | {same.DonePct,5:0.0} | {same.WetWasted / (double)same.Days,4:0.00} | {same.IdleWithWork / (double)same.Days,4:0.00} | {same.StepRatio,4:0.00}");
                    }

            Console.WriteLine("\nE3 - practice nights (REINFORCE + demos as regulariser), starter + k=2, same farm");
            foreach (Style style in new[] { Style.Reading, Style.Serpentine })
                foreach (int nights in new[] { 0, 3, 10 })
                {
                    var (same, _, _) = Run(style, 2, true, nights);
                    Console.WriteLine($"  {style,-10} nights={nights,2}: agree {same.AgreePct,5:0.0}% | done {same.DonePct,5:0.0}% | wet {same.WetWasted / (double)same.Days:0.00}/day | idle {same.IdleWithWork / (double)same.Days:0.00}/day | steps x{same.StepRatio:0.00}");
                }

            Console.WriteLine("\nE4 - in-session learning vs night training, starter, Reading (agree% same farm)");
            foreach (int k in new[] { 1, 2, 3 })
            {
                var (oneP, _, _) = Run(Style.Reading, k, true, 0, epochs: 1);
                var (replay, _, replayMs) = Run(Style.Reading, k, true, 0, epochs: 0, asYouGo: true);
                var (night, _, _) = Run(Style.Reading, k, true, 0);
                Console.WriteLine($"  k={k}: one pass {oneP.AgreePct:0.0}% | replay-as-you-go {replay.AgreePct:0.0}% ({replayMs / Math.Max(1, k):0} ms per day, spread over the session) | night {night.AgreePct:0.0}%");
            }

            Console.WriteLine("\nE6 - imperfect player: a share of choices ignore their own style (label = what they did); starter, night training");
            foreach (Style style in new[] { Style.Reading, Style.Serpentine })
                foreach (double noise in new[] { 0.1, 0.2, 0.3 })
                {
                    var line = new List<string>();
                    foreach (int k in new[] { 2, 3, 5 })
                    {
                        var (same, _, _) = Run(style, k, true, 0, noise: noise);
                        line.Add($"k={k} {same.AgreePct,5:0.0}% done {same.DonePct,5:0.0}%");
                    }
                    Console.WriteLine($"  {style,-10} noise {noise:0.0}: {string.Join(" | ", line)}");
                }

            Console.WriteLine("\nE5 - cost");
            Timing();
            Console.WriteLine($"\nTotal run: {total.Elapsed.TotalSeconds:0.0} s");
        }

        private static Mlp starterCache;

        private static Mlp Starter()
        {
            if (starterCache != null) return starterCache.Copy();
            var s = new Mlp(Features.Count, 16, 7);
            var pre = new List<Demo>();
            var pr = new Random(1000);
            for (int i = 0; i < 300; i++) pre.AddRange(Learn.Record(Grid.NewFarm(pr).NewDay(pr), Style.Nearest, out _));
            Learn.Clone(s, pre, 8, pr);
            starterCache = s;
            return s.Copy();
        }

        private static (Score same, Score fresh, double trainMs) Run(Style style, int k, bool fromStarter, int practiceNights,
            int epochs = Epochs, bool asYouGo = false, double noise = 0)
        {
            var same = new Score();
            var fresh = new Score();
            double trainMs = 0;
            for (int t = 0; t < Trials; t++)
            {
                var r = new Random(50 + t);
                Grid farm = Grid.NewFarm(r);
                Mlp net = fromStarter ? Starter() : new Mlp(Features.Count, 16, 100 + t);
                var demos = new List<Demo>();
                var nr = new Random(700 + t);
                for (int d = 0; d < k; d++) demos.AddRange(Learn.Record(farm.NewDay(r), style, out _, noise, noise > 0 ? nr : null));
                var sw = Stopwatch.StartNew();
                if (asYouGo)
                    for (int i = 0; i < demos.Count; i++) Learn.Clone(net, demos.GetRange(0, i + 1), 1, r);   // after each demo decision, one pass over the session so far
                if (demos.Count > 0 && epochs > 0) Learn.Clone(net, demos, epochs, r);
                for (int n = 0; n < practiceNights; n++)
                {
                    for (int p = 0; p < 10; p++) Learn.Practice(net, farm.NewDay(r), r);
                    if (demos.Count > 0) Learn.Clone(net, demos, 3, r);
                }
                trainMs += sw.Elapsed.TotalMilliseconds;
                var er = new Random(9000 + t);
                for (int d = 0; d < EvalDays; d++) same.Add(Eval.Day(net, farm.NewDay(er), style));
                for (int d = 0; d < EvalDays; d++) fresh.Add(Eval.Day(net, Grid.NewFarm(er).NewDay(er), style));
            }
            return (same, fresh, trainMs / Trials);
        }

        private static void Timing()
        {
            var r = new Random(4);
            Grid farm = Grid.NewFarm(r);
            Mlp net = Starter();
            var demos = new List<Demo>();
            for (int d = 0; d < 3; d++) demos.AddRange(Learn.Record(farm.NewDay(r), Style.Reading, out _));

            var sw = Stopwatch.StartNew();
            Learn.Clone(net, demos, Epochs, r);
            sw.Stop();
            Console.WriteLine($"  night BC, 3 demo days ({demos.Count} decisions) x {Epochs} epochs: {sw.Elapsed.TotalMilliseconds:0.0} ms");

            sw.Restart();
            for (int p = 0; p < 10; p++) Learn.Practice(net, farm.NewDay(r), r);
            Learn.Clone(net, demos, 3, r);
            sw.Stop();
            Console.WriteLine($"  one practice night (10 practice days + 3 BC epochs): {sw.Elapsed.TotalMilliseconds:0.0} ms");

            Grid g = farm.NewDay(r);
            var c = Rules.Candidates(g);
            int reps = 2000;
            sw.Restart();
            for (int i = 0; i < reps; i++) net.Probs(Features.Extract(g, Rules.Candidates(g)), out _);
            sw.Stop();
            Console.WriteLine($"  one decision (mask + features + scoring, {c.Count} candidates): {1000.0 * sw.Elapsed.TotalMilliseconds / reps:0.0} us");

            sw.Restart();
            for (int i = 0; i < reps; i++) Learn.Clone(net, new List<Demo> { demos[i % demos.Count] }, 1, r);
            sw.Stop();
            Console.WriteLine($"  one in-session update (single demo decision): {1000.0 * sw.Elapsed.TotalMilliseconds / reps:0.0} us");
            Console.WriteLine($"  parameters: {Features.Count * 16 + 16 + 16 + 1} ({Features.Count} features, {Features.Reserved} reserved for tiers, 16 hidden)");
        }
    }
}
