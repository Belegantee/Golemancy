// PROTOTYPE - NOT FOR PRODUCTION
// Question: Inside the real game, does watching a golem learn by following you feel like magic, and
// does it reach useful watering/harvesting in your own style in reasonable time?
// Date: 2026-12-04
//
// The brain: a small MLP that scores candidate actions from hand-made features (Spike 3), softmax with
// temperature and a min_p tail cut. Features are computed from a "viewpoint" (the demonstrator for a
// demonstration, the golem when it decides alone), so the teacher's style reaches the net (condition C6).
using Microsoft.Xna.Framework;

namespace GolemancyApprentice
{
    // Till, Plant and Forage come with the copper tier (quick spec golem-activities-and-tiers, A5 to A7)
    internal enum Act { Water, Harvest, Clear, Refill, Store, Till, Plant, Forage }

    /// <summary>A candidate action. Tile is the crop, the debris, the water tile or the chest.</summary>
    internal sealed record Cand(Act Act, Point Tile, bool Dry, bool Ready);

    /// <summary>Everything a decision needs, frozen at one moment (a snapshot).</summary>
    internal sealed class View
    {
        public Point From;                 // whose position: the teacher's or the golem's
        public Point? Last, Prev;          // the last two tile actions (water/harvest) of that viewpoint today
        public List<Cand> Cands = new();
        public int CropTiles;              // crop tiles inside the area
        public int TimeOfDay;
        public float WaterFrac;            // water in hands (golem) or in the can (teacher), 0..1
        public float BagFrac;              // how full the bag (golem) or inventory (teacher) is, 0..1
        public float SeedFrac;             // seeds it could plant now (bag and chests it may take from), 0..1
        public HashSet<Point> Habit;       // tiles where the teacher usually works (copper: watched from afar too), or null
    }

    internal static class Features
    {
        public const int Count = 34;

        public static bool IsTileAct(Act a) => a is Act.Water or Act.Harvest or Act.Clear or Act.Till or Act.Plant or Act.Forage;

        public static List<float[]> Extract(View v)
        {
            var c = v.Cands;
            var needed = c.Where(k => IsTileAct(k.Act) && Needed(k, v)).ToList();
            int Man(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
            var dists = needed.Select(k => Man(k.Tile, v.From)).Distinct().OrderBy(d => d).ToList();
            var byRow = needed.OrderBy(k => k.Tile.Y).ThenBy(k => k.Tile.X).Select(k => k.Tile).Distinct().ToList();
            var byCol = needed.OrderBy(k => k.Tile.X).ThenBy(k => k.Tile.Y).Select(k => k.Tile).Distinct().ToList();
            int minD = dists.Count > 0 ? dists[0] : 0;
            bool hasLast = v.Last.HasValue;
            int ldy = 0, ldx = 0;
            if (v.Last.HasValue && v.Prev.HasValue) { ldy = Math.Sign(v.Last.Value.Y - v.Prev.Value.Y); ldx = Math.Sign(v.Last.Value.X - v.Prev.Value.X); }
            float workLeft = v.CropTiles > 0 ? Math.Min(1f, needed.Where(k => k.Act != Act.Clear).Select(k => k.Tile).Distinct().Count() / (float)v.CropTiles) : 0;

            static float Rank(int i, int n) => i < 0 ? 1f : (n > 1 ? i / (float)(n - 1) : 0f);
            var outList = new List<float[]>(c.Count);
            foreach (Cand k in c)
            {
                var f = new float[Count];
                bool tileAct = IsTileAct(k.Act);
                bool need = tileAct && Needed(k, v);
                int d = Man(k.Tile, v.From);
                f[0] = 1f;
                f[1] = k.Act == Act.Water ? 1 : 0;
                f[2] = k.Act == Act.Harvest ? 1 : 0;
                f[3] = Needed(k, v) ? 1 : 0;
                f[4] = k.Act == Act.Water && !k.Dry ? 1 : 0;                  // wasteful: wet tile
                f[5] = Math.Min(d, 40) / 40f;
                f[6] = need ? Rank(dists.IndexOf(d), dists.Count) : 1f;
                f[7] = need && d == minD ? 1 : 0;
                f[8] = Math.Clamp((k.Tile.Y - v.From.Y) / 10f, -1, 1);
                f[9] = Math.Clamp((k.Tile.X - v.From.X) / 10f, -1, 1);
                if (hasLast && tileAct)
                {
                    Point l = v.Last.Value;
                    f[10] = Math.Min(Man(k.Tile, l), 20) / 20f;
                    f[11] = k.Tile.Y == l.Y ? 1 : 0;
                    f[12] = k.Tile.X == l.X ? 1 : 0;
                }
                else
                    f[10] = 1f;
                f[13] = need ? Rank(byRow.IndexOf(k.Tile), byRow.Count) : 1f;
                f[14] = need ? Rank(byCol.IndexOf(k.Tile), byCol.Count) : 1f;
                if (need)
                {
                    var row = needed.Where(x => x.Tile.Y == k.Tile.Y).Select(x => x.Tile.X).Distinct().OrderBy(x => x).ToList();
                    var col = needed.Where(x => x.Tile.X == k.Tile.X).Select(x => x.Tile.Y).Distinct().OrderBy(y => y).ToList();
                    f[15] = Rank(row.IndexOf(k.Tile.X), row.Count);
                    f[16] = Rank(col.IndexOf(k.Tile.Y), col.Count);
                }
                else { f[15] = 1f; f[16] = 1f; }
                f[17] = hasLast ? 1 : 0;
                f[18] = ldy;
                f[19] = ldx;
                f[20] = workLeft;
                f[21] = Math.Clamp((v.TimeOfDay / 100 * 60 + v.TimeOfDay % 100 - 360) / 1200f, 0, 1);
                f[22] = k.Act == Act.Clear ? 1 : 0;
                f[23] = k.Act == Act.Refill ? 1 : 0;
                f[24] = k.Act == Act.Store ? 1 : 0;
                f[25] = v.WaterFrac;
                f[26] = v.WaterFrac <= 0 ? 1 : 0;
                f[27] = v.BagFrac;
                f[28] = v.BagFrac >= 1 ? 1 : 0;
                f[29] = k.Act == Act.Till ? 1 : 0;
                f[30] = k.Act == Act.Plant ? 1 : 0;
                f[31] = k.Act == Act.Forage ? 1 : 0;
                f[32] = v.SeedFrac;
                f[33] = v.Habit != null && v.Habit.Contains(k.Tile) ? 1 : 0;   // "you usually work here"
                outList.Add(f);
            }
            return outList;
        }

        /// <summary>Does the target need the action? (water: dry tile; harvest: ripe; refill: hands not full; store: something to store).</summary>
        public static bool Needed(Cand k, View v) => k.Act switch
        {
            Act.Water => k.Dry,
            Act.Harvest => k.Ready,
            Act.Clear => true,
            Act.Refill => v.WaterFrac < 1f,
            Act.Store => v.BagFrac > 0f,
            Act.Till or Act.Plant or Act.Forage => true,   // only offered when they make sense (see BuildView)
            _ => false,
        };
    }

    /// <summary>The MLP from Spike 3, with public arrays so it can be saved as JSON.</summary>
    internal sealed class Mlp
    {
        public int F { get; set; }
        public int H { get; set; }
        public float[] W1 { get; set; }
        public float[] B1 { get; set; }
        public float[] W2 { get; set; }
        public float B2 { get; set; }
        private float[] gw1, gb1, gw2, m, v, h; private float gb2; private int t;
        public float Lr = 0.01f;

        public Mlp() { }

        public static Mlp Create(int f, int hidden, int seed)
        {
            var n = new Mlp { F = f, H = hidden, W1 = new float[hidden * f], B1 = new float[hidden], W2 = new float[hidden] };
            var r = new Random(seed);
            float s1 = (float)Math.Sqrt(1.0 / f), s2 = (float)Math.Sqrt(1.0 / hidden);
            for (int i = 0; i < n.W1.Length; i++) n.W1[i] = (float)(r.NextDouble() * 2 - 1) * s1;
            for (int i = 0; i < n.W2.Length; i++) n.W2[i] = (float)(r.NextDouble() * 2 - 1) * s2;
            return n;
        }

        /// <summary>Grow the input layer with zero weights, so a saved brain keeps every score it had.</summary>
        public void ExpandInputs(int newF)
        {
            if (newF <= this.F) return;
            var w = new float[this.H * newF];
            for (int j = 0; j < this.H; j++) Array.Copy(this.W1, j * this.F, w, j * newF, this.F);
            this.W1 = w; this.F = newF; this.h = null;
        }

        private void Ensure()
        {
            if (this.h != null) return;
            this.gw1 = new float[this.W1.Length]; this.gb1 = new float[this.B1.Length]; this.gw2 = new float[this.W2.Length];
            int n = this.W1.Length + this.B1.Length + this.W2.Length + 1;
            this.m = new float[n]; this.v = new float[n]; this.h = new float[this.H];
        }

        public float Score(float[] x)
        {
            this.Ensure();
            float s = this.B2;
            for (int j = 0; j < this.H; j++)
            {
                float a = this.B1[j]; int o = j * this.F;
                for (int i = 0; i < this.F; i++) a += this.W1[o + i] * x[i];
                this.h[j] = MathF.Tanh(a);
                s += this.W2[j] * this.h[j];
            }
            return s;
        }

        public void Back(float[] x, float g)
        {
            this.Score(x);
            this.gb2 += g;
            for (int j = 0; j < this.H; j++)
            {
                this.gw2[j] += g * this.h[j];
                float gh = g * this.W2[j] * (1 - this.h[j] * this.h[j]);
                this.gb1[j] += gh; int o = j * this.F;
                for (int i = 0; i < this.F; i++) this.gw1[o + i] += gh * x[i];
            }
        }

        public void Step()
        {
            this.Ensure();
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
            Upd(this.W1, this.gw1); Upd(this.B1, this.gb1); Upd(this.W2, this.gw2);
            this.m[k] = b1m * this.m[k] + (1 - b1m) * this.gb2;
            this.v[k] = b2m * this.v[k] + (1 - b2m) * this.gb2 * this.gb2;
            this.B2 -= this.Lr * (this.m[k] / c1) / (MathF.Sqrt(this.v[k] / c2) + eps);
            this.gb2 = 0;
        }

        /// <summary>Softmax over the candidates' scores, computed in double, with temperature and min_p.</summary>
        public double[] Probs(List<float[]> xs, double temperature, double minP)
        {
            double[] s = xs.Select(x => (double)this.Score(x)).ToArray();
            double mx = s.Max();
            double tt = Math.Max(temperature, 1e-4);
            double[] p = s.Select(z => Math.Exp((z - mx) / tt)).ToArray();
            double sum = p.Sum();
            for (int i = 0; i < p.Length; i++) p[i] /= sum;
            if (minP > 0)
            {
                double pmax = p.Max();
                for (int i = 0; i < p.Length; i++) if (p[i] < minP * pmax) p[i] = 0;
                sum = p.Sum();
                for (int i = 0; i < p.Length; i++) p[i] /= sum;
            }
            return p;
        }
    }

    /// <summary>One demonstration: the candidates' features (teacher's viewpoint) and which one the teacher did.</summary>
    internal sealed class Demo
    {
        public List<float[]> X { get; set; }
        public int Label { get; set; }
        public string Act { get; set; }
    }

    internal static class Learn
    {
        /// <summary>Behaviour cloning over all demos for a few epochs (cross-entropy at T = 1).</summary>
        public static double Clone(Mlp net, List<Demo> demos, int epochs, Random r)
        {
            if (demos.Count == 0) return 0;
            int[] order = Enumerable.Range(0, demos.Count).ToArray();
            int hits = 0, seen = 0;
            for (int e = 0; e < epochs; e++)
            {
                for (int i = order.Length - 1; i > 0; i--) { int j = r.Next(i + 1); (order[i], order[j]) = (order[j], order[i]); }
                foreach (int k in order)
                {
                    Demo d = demos[k];
                    if (d.X.Count < 2) continue;   // nothing to choose between
                    double[] p = net.Probs(d.X, 1.0, 0);
                    if (e == epochs - 1) { seen++; if (Array.IndexOf(p, p.Max()) == d.Label) hits++; }
                    for (int i = 0; i < p.Length; i++)
                    {
                        float g = (float)(p[i] - (i == d.Label ? 1 : 0));
                        if (g != 0) net.Back(d.X[i], g);
                    }
                    net.Step();
                }
            }
            return seen == 0 ? 0 : hits / (double)seen;
        }
    }
}
