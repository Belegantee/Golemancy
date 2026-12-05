// PROTOTYPE - NOT FOR PRODUCTION
using System.Globalization;
using System.Text.Json;
using GolemancyApprentice;
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;
using ActionNet = GolemancyApprentice.Mlp;

namespace GolemancyDayReplay;

internal sealed record Result(int Watered, int Harvested, int Trips, int Spilled, int Ticks, int FailedWalks, int? CompletionTicks);
internal sealed record Experience(List<float[]> Features, double[] Probabilities, int Choice, double Reward);

internal sealed class FarmDay
{
    public int DryCount { get; }
    public int RipeCount { get; }
    private const int WaterCap = 8, BagCap = 10, ActionTicks = 54, WalkTicks = 26, StayTicks = 12;
    private const int DayTicks = 13 * 6 * 420;
    private static readonly Point Source = new(0, 3), Chest = new(10, 4);
    private static readonly Point[] Directions = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
    private readonly HashSet<Point> dry = new(), ripe = new(), arable = new();
    private readonly HashSet<(Act, Point)> failedActions = new();
    private readonly Dictionary<(Act, Point), int> retryAfter = new();
    private readonly StepPolicy steps = new();
    private Point at = new(1, 3);
    private Point? last, previous;
    private int water, bag, ticks, trips, spilled, failedWalks;

    private readonly bool beans;
    private int? completionTicks;
    private readonly ImportedFarm replay;
    private readonly List<ReplayAction> actionLog = new();
    public IReadOnlyList<ReplayAction> ActionLog => this.actionLog;

    public FarmDay(bool beans = false)
    {
        this.beans = beans;
        if (beans)
        {
            // Two rows on each side of the central corridor, five trellises per row.
            foreach (int y in new[] { 2, 3, 5, 6 })
            for (int x = 2; x <= 6; x++)
            {
                var tile = new Point(x, y);
                this.dry.Add(tile);
                this.ripe.Add(tile);
            }
            this.DryCount = this.dry.Count;
            this.RipeCount = this.ripe.Count;
            this.arable.UnionWith(this.dry);
            return;
        }

        for (int y = 2; y <= 4; y++)
        for (int x = 2; x <= 7; x++)
            this.dry.Add(new Point(x, y));

        for (int y = 6; y <= 8; y++)
        for (int x = 3; x <= 6; x++)
            this.ripe.Add(new Point(x, y));

        this.DryCount = this.dry.Count;
        this.RipeCount = this.ripe.Count;
        this.arable.UnionWith(this.dry);
        this.arable.UnionWith(this.ripe);
    }

    public FarmDay(ImportedFarm replay) : this(false)
    {
        this.replay = replay;
        this.at = new Point(replay.StartX, replay.StartY);
        this.dry.Clear(); this.ripe.Clear(); this.arable.Clear();
        foreach (ReplaySoil tile in replay.Soil)
        {
            var p = new Point(tile.X, tile.Y);
            if (tile.Dry) this.dry.Add(p);
            if (tile.Ripe) this.ripe.Add(p);
            this.arable.Add(p);
        }
        this.DryCount = this.dry.Count;
        this.RipeCount = this.ripe.Count;
        if (!this.Passable(this.at))
            throw new InvalidOperationException("A saída da casinha está bloqueada na cópia do mapa.");
    }

    public View Snapshot(bool teacher = false)
    {
        int minutes = 360 + this.ticks / 420 * 10;
        var view = new View
        {
            From = this.at, Last = this.last, Prev = this.previous,
            CropTiles = this.replay?.Soil.Count(s => s.HasCrop) ?? (this.beans ? this.arable.Count : this.ripe.Count), TimeOfDay = minutes / 60 * 100 + minutes % 60,
            WaterFrac = this.water / (float)WaterCap, BagFrac = this.bag / (float)BagCap,
        };
        if (teacher || (this.replay == null || this.replay.Unlocked.Contains(Act.Water))
            && (this.water > 0 || this.replay != null && !this.replay.Unlocked.Contains(Act.Refill)))
            foreach (Point tile in this.dry.OrderBy(t => t.Y).ThenBy(t => t.X))
                view.Cands.Add(new Cand(Act.Water, tile, true, (this.beans || this.replay != null) && this.ripe.Contains(tile)));
        if (teacher || this.bag < BagCap && (this.replay == null || this.replay.Unlocked.Contains(Act.Harvest)))
            foreach (Point tile in this.ripe.Where(t => !this.beans || !this.dry.Contains(t)).OrderBy(t => t.Y).ThenBy(t => t.X))
                view.Cands.Add(new Cand(Act.Harvest, tile, this.replay != null && this.dry.Contains(tile), true));
        Point? source = this.replay == null ? Source : this.NearestWater();
        if (source is Point waterTile && (this.replay == null || this.replay.Unlocked.Contains(Act.Refill))
            && this.water < WaterCap && (this.dry.Count > 0 || view.Cands.Count > 0 || this.bag > 0))
            view.Cands.Add(new Cand(Act.Refill, waterTile, false, false));
        if (this.bag > 0 && this.replay == null)
            view.Cands.Add(new Cand(Act.Store, Chest, false, false));
        if (this.bag > 0 && this.replay?.Unlocked.Contains(Act.Store) == true)
            foreach (Point chest in this.replay.ChestTiles)
                view.Cands.Add(new Cand(Act.Store, chest, false, false));
        view.Cands.RemoveAll(c => !Features.Needed(c, view) || (this.beans || this.replay != null
            ? this.retryAfter.GetValueOrDefault((c.Act, c.Tile)) > this.ticks
            : this.failedActions.Contains((c.Act, c.Tile))));
        return view;
    }

    public (Result Result, List<Experience> Experience) Run(ActionNet net, int seed, bool record)
    {
        var random = new Random(seed);
        var trajectory = new List<Experience>();
        while (this.ticks < DayTicks)
        {
            View view = this.Snapshot();
            if (this.replay != null && !this.replay.Unlocked.Contains(Act.Store)
                && (this.bag >= BagCap || (this.bag > 0 && this.dry.Count == 0 && this.ripe.Count == 0)))
            {
                Point? chest = this.replay.ChestTiles.Where(t => this.retryAfter.GetValueOrDefault((Act.Store, t)) <= this.ticks)
                    .OrderBy(t => Distance(t, this.at)).Cast<Point?>().FirstOrDefault();
                if (chest is Point storage)
                {
                    this.Apply(new Cand(Act.Store, storage, false, false));
                    continue;
                }
            }
            if (view.Cands.Count == 0)
            {
                int retry = this.retryAfter.Values.Where(t => t > this.ticks).DefaultIfEmpty(DayTicks).Min();
                if ((!this.beans && this.replay == null) || retry >= DayTicks || (this.dry.Count == 0 && this.ripe.Count == 0)) break;
                this.ticks = retry;
                continue;
            }
            var features = Features.Extract(view);
            double[] probabilities = net.Probs(features, 0.35, 0.05);
            int choice = Sample(probabilities, random);
            Result before = this.Measure();
            if (this.replay != null && probabilities.Length > 1)
            {
                var top = probabilities.OrderByDescending(x => x).Take(2).ToArray();
                double doubt = 1 - (top[0] - top[1]);
                if (doubt > 0.55) this.ticks += (int)(doubt * 60);
            }
            this.Apply(view.Cands[choice]);
            if (record)
            {
                Result after = this.Measure();
                double reward = after.Watered - before.Watered + after.Harvested - before.Harvested
                    - 0.30 * (after.Spilled - before.Spilled) - 0.0015 * (after.Ticks - before.Ticks)
                    - 0.5 * (after.FailedWalks - before.FailedWalks);
                trajectory.Add(new Experience(features, probabilities, choice, reward));
            }
        }
        int endSpill = this.water;
        this.Spill();
        if (trajectory.Count > 0 && endSpill > 0)
        {
            Experience final = trajectory[^1];
            trajectory[^1] = final with { Reward = final.Reward - 0.30 * endSpill };
        }
        return (this.Measure(), trajectory);
    }

    public static List<Demo> InitialDemos(bool beans)
    {
        // Fixed teacher labels only. The autonomous runner never sees this sequence.
        var day = new FarmDay(beans);
        var observations = beans ? new (Act Action, Point At)[]
        {
            (Act.Refill, Source), (Act.Water, new(2, 2)), (Act.Water, new(3, 2)),
            (Act.Harvest, new(2, 2)), (Act.Harvest, new(3, 2)), (Act.Store, Chest),
            (Act.Refill, Source), (Act.Water, new(4, 2)), (Act.Water, new(5, 2)),
            (Act.Harvest, new(4, 2)), (Act.Store, Chest),
        } : new (Act Action, Point At)[]
        {
            (Act.Refill, Source), (Act.Water, new(2, 2)), (Act.Water, new(3, 2)),
            (Act.Harvest, new(3, 6)), (Act.Harvest, new(4, 6)), (Act.Store, Chest),
            (Act.Refill, Source), (Act.Water, new(4, 2)), (Act.Water, new(5, 2)),
            (Act.Harvest, new(5, 6)), (Act.Store, Chest),
        };
        var demos = new List<Demo>();
        foreach (var (action, tile) in observations)
        {
            View view = day.Snapshot(teacher: true);
            int label = view.Cands.FindIndex(c => c.Act == action && c.Tile == tile);
            if (label < 0 || view.Cands.Count < 2) throw new InvalidOperationException("Demonstração inválida.");
            demos.Add(new Demo { X = Features.Extract(view), Label = label, Act = action.ToString() });
            if (!day.Apply(view.Cands[label])) throw new InvalidOperationException("Demonstração sem efeito.");
        }
        return demos;
    }

    private Result Measure() => new(DryCount - this.dry.Count, RipeCount - this.ripe.Count,
        this.trips, this.spilled, this.ticks, this.failedWalks, this.completionTicks);

    private bool Apply(Cand choice)
    {
        int started = this.ticks;
        int discarded = this.spilled;
        if (choice.Act is Act.Harvest or Act.Store) this.Spill();
        if (this.replay != null && choice.Act == Act.Water && this.water == 0)
            this.Apply(new Cand(Act.Refill, this.NearestWater() ?? choice.Tile, false, false));
        if (!this.Walk(choice.Tile, choice.Act == Act.Refill) || this.ticks + ActionTicks > DayTicks)
        {
            this.failedWalks++;
            if (this.beans || this.replay != null) this.retryAfter[(choice.Act, choice.Tile)] = this.ticks + 600;
            else this.failedActions.Add((choice.Act, choice.Tile));
            this.LogAction(started, discarded, choice, false);
            return false;
        }

        this.ticks += ActionTicks;
        switch (choice.Act)
        {
            case Act.Refill:
                this.water = WaterCap;
                this.trips++;
                break;
            case Act.Water:
                if (this.water <= 0 || !this.dry.Remove(choice.Tile))
                    throw new InvalidOperationException("Rega ilegal.");
                this.water--;
                break;
            case Act.Harvest:
                if (this.bag >= BagCap || (this.beans && this.dry.Contains(choice.Tile)) || !this.ripe.Remove(choice.Tile))
                    throw new InvalidOperationException("Colheita ilegal.");
                this.bag++;
                break;
            case Act.Store:
                this.bag = 0;
                break;
        }
        if (choice.Act is Act.Water or Act.Harvest)
            (this.previous, this.last) = (this.last, choice.Tile);
        if (this.dry.Count == 0 && this.ripe.Count == 0)
            this.completionTicks ??= this.ticks;
        this.LogAction(started, discarded, choice, true);
        return true;
    }

    private void LogAction(int started, int discarded, Cand choice, bool ok)
    {
        if (this.replay != null)
            this.actionLog.Add(new ReplayAction(started, this.ticks, choice.Act, choice.Tile, this.at,
                ok, this.water, this.bag, this.spilled - discarded, this.DryCount - this.dry.Count,
                this.RipeCount - this.ripe.Count));
    }

    private Point? NearestWater() => this.replay.WaterTiles
        .Where(p => Math.Abs(p.X - this.at.X) <= 30 && Math.Abs(p.Y - this.at.Y) <= 30)
        .OrderBy(p => Distance(p, this.at)).ThenBy(p => p.X).ThenBy(p => p.Y)
        .Cast<Point?>().FirstOrDefault();

    private void Spill()
    {
        if (this.water == 0) return;
        this.spilled += this.water;
        this.water = 0;
        this.ticks += ActionTicks;
    }

    private bool Walk(Point target, bool refill)
    {
        var access = this.FindAccess(target, refill);
        if (access is not { } reachable) return false;
        (Point arrival, int cost) = reachable;
        int closest = int.MaxValue, repeats = 0;
        var seen = new HashSet<Point>();
        for (int i = 0; i <= cost * 3 + 16; i++)
        {
            if (this.at == arrival) return true;
            if (this.ticks >= DayTicks || repeats >= 16) return false;
            int remaining = Distance(this.at, arrival);
            bool first = seen.Add(this.at);
            if (remaining < closest) { closest = remaining; repeats = 0; }
            else if (!first) repeats++;

            Point next = this.steps.Choose(this.at, arrival, 0, this.ReadTile, -1);
            if (!this.Passable(next) || Distance(this.at, next) > 1)
                throw new InvalidOperationException("Passo ilegal.");
            this.ticks += next == this.at ? StayTicks : WalkTicks;
            this.at = next;
        }
        return false;
    }

    private (Point Tile, int Cost)? FindAccess(Point target, bool refill)
    {
        var stands = Directions.Select(d => target + d).Append(target).Where(this.Passable).ToList();
        if (!this.beans && this.replay == null)
        {
            Point nearest = stands.OrderBy(p => Distance(p, this.at)).First();
            return (nearest, Distance(this.at, nearest));
        }

        // Trellises block movement after harvest too. BFS only supplies a legal
        // interaction tile and a budget. StepPolicy chooses each actual step.
        var seen = new HashSet<Point> { this.at };
        var queue = new Queue<(Point Tile, int Cost)>();
        queue.Enqueue((this.at, 0));
        while (queue.TryDequeue(out var current))
        {
            if (refill && this.replay != null
                ? Directions.Any(d => this.replay.WaterSet.Contains(current.Tile + d))
                : stands.Contains(current.Tile)) return current;
            foreach (Point direction in Directions)
            {
                Point next = current.Tile + direction;
                if (this.Passable(next) && seen.Add(next))
                    queue.Enqueue((next, current.Cost + 1));
            }
        }
        return null;
    }

    private bool Passable(Point p) => this.replay != null
        ? this.replay.TileAt(p) is '.' or '='
        : p.X >= 0 && p.X <= 11 && p.Y >= 0 && p.Y <= 10
        && p != Source && p != Chest && (!this.beans || !this.arable.Contains(p));
    private Tl ReadTile(Point p) => !this.Passable(p) ? Tl.Block : this.replay?.TileAt(p) == '=' ? Tl.Path
        : this.arable.Contains(p) ? Tl.Crop : Tl.Grass;
    private static int Distance(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    private static int Sample(double[] p, Random random)
    {
        double draw = random.NextDouble();
        for (int i = 0; i < p.Length; i++)
            if ((draw -= p[i]) < 0) return i;
        return Array.FindLastIndex(p, x => x > 0);
    }
}

internal static class Program
{
    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length > 0 && args[0] == "--replay-dia6") return ReplaySavedDay.Run(args);
        int days = args.Length > 0 ? int.Parse(args[0]) : 30;
        int seeds = args.Length > 1 ? int.Parse(args[1]) : 16;
        bool practice = args.Contains("--resultado");
        bool beans = args.Contains("--vagens20");
        int exportIndex = Array.IndexOf(args, "--exportar-cerebros");
        string exportDirectory = null;
        if (exportIndex >= 0)
        {
            if (!beans || !practice || days != 30 || exportIndex + 1 >= args.Length)
                throw new ArgumentException("A exportação exige 30 dias, --resultado, --vagens20 e uma pasta de destino.");
            exportDirectory = Path.GetFullPath(args[exportIndex + 1]);
            Directory.CreateDirectory(exportDirectory);
            foreach (string name in new[] { "dia-01.json", "dia-30.json", "avaliacao-semente-01.csv" })
                if (File.Exists(Path.Combine(exportDirectory, name)))
                    throw new IOException($"O arquivo {name} já existe na pasta de exportação.");
        }
        if (days < 1 || seeds < 1) throw new ArgumentOutOfRangeException(nameof(args));
        string[] modes = practice ? new[] { "congelado", "repeticao", "resultado" } : new[] { "congelado", "repeticao" };
        var demos = FarmDay.InitialDemos(beans);
        var rows = new Dictionary<(string, int), List<Result>>();
        const string Header = "modo,dia,rega_media,colheita_media,viagens_media,descarte_medio,regas_por_viagem,ticks_medios,percursos_falhos_media";
        Console.WriteLine(beans ? Header + ",sementes_completas,sementes_incompletas,ticks_ate_completar_media,ticks_ate_completar_min,ticks_ate_completar_max" : Header);
        foreach (string mode in modes)
        for (int seed = 1; seed <= seeds; seed++)
        {
            var net = ActionNet.Create(Features.Count, 16, 7);
            var trainRandom = new Random(9000 + seed);
            for (int i = 1; i <= demos.Count; i++)
                GolemancyApprentice.Learn.Clone(net, demos.Take(i).ToList(), 2, trainRandom);
            Result initial = null;
            for (int day = 1; day <= days; day++)
            {
                // Same paired draws across all evaluation days and modes.
                Result result = new FarmDay(beans).Run(net, 1000 + seed, record: false).Result;
                if (exportDirectory != null && mode == "resultado" && seed == 1 && (day == 1 || day == 30))
                    ExportCheckpoint(exportDirectory, day, net, result);
                initial ??= result;
                if (mode == "congelado" && result != initial)
                    throw new InvalidOperationException("O controle congelado mudou com a mesma semente.");
                if (!rows.TryGetValue((mode, day), out var batch))
                    rows.Add((mode, day), batch = new List<Result>());
                batch.Add(result);

                if (day == days) continue;
                if (mode == "repeticao")
                    GolemancyApprentice.Learn.Clone(net, demos, 30, trainRandom);
                if (mode == "resultado")
                {
                    // One autonomous practice rollout, with an independent draw stream.
                    var experience = new FarmDay(beans).Run(net, 2000 + seed * 100003 + day, record: true).Experience;
                    TrainByResult(net, experience);
                }
            }
        }
        foreach (int day in Enumerable.Range(1, days))
        foreach (string mode in modes)
        {
            var batch = rows[(mode, day)];
            double trips = batch.Sum(r => r.Trips);
            double perTrip = trips > 0 ? batch.Sum(r => r.Watered) / trips : 0;
            string metrics = $"{mode},{day},{batch.Average(r => r.Watered):F3},{batch.Average(r => r.Harvested):F3},{batch.Average(r => r.Trips):F3},{batch.Average(r => r.Spilled):F3},{perTrip:F3},{batch.Average(r => r.Ticks):F1},{batch.Average(r => r.FailedWalks):F3}";
            if (beans)
            {
                if (batch.Any(r => r.Watered > 20 || r.Harvested > r.Watered
                    || r.CompletionTicks.HasValue != (r.Watered == 20 && r.Harvested == 20)))
                    throw new InvalidOperationException("Contagem de vagens ou conclusão inconsistente.");
                var complete = batch.Where(r => r.CompletionTicks.HasValue).Select(r => r.CompletionTicks.Value).ToList();
                metrics += $",{complete.Count},{batch.Count - complete.Count},";
                metrics += complete.Count == 0 ? ",," : $"{complete.Average():F1},{complete.Min()},{complete.Max()}";
            }
            Console.WriteLine(metrics);
        }
        return 0;
    }

    private static void ExportCheckpoint(string directory, int day, ActionNet net, Result measured)
    {
        string json = JsonSerializer.Serialize(net, new JsonSerializerOptions { WriteIndented = true });
        ActionNet restored = JsonSerializer.Deserialize<ActionNet>(json);
        Result verification = new FarmDay(beans: true).Run(restored, 1001, record: false).Result;
        if (verification != measured)
            throw new InvalidOperationException("A avaliação mudou após carregar os pesos exportados.");

        using (var stream = new FileStream(Path.Combine(directory, $"dia-{day:D2}.json"), FileMode.CreateNew))
        using (var writer = new StreamWriter(stream))
            writer.WriteLine(json);

        string csv = Path.Combine(directory, "avaliacao-semente-01.csv");
        using var metrics = new StreamWriter(new FileStream(csv, day == 1 ? FileMode.CreateNew : FileMode.Append));
        if (day == 1)
            metrics.WriteLine("dia,treinos_autonomos,seed_avaliacao,regas,colheitas,viagens,descarte,ticks_ate_completar");
        metrics.WriteLine($"{day},{day - 1},1001,{measured.Watered},{measured.Harvested},{measured.Trips},{measured.Spilled},{measured.CompletionTicks}");
    }

    // Experimental only. REINFORCE with discounted returns and mean baseline,
    // adapted from GolemancyBrainSpike.Learn.Practice to the game's action MLP.
    private static void TrainByResult(ActionNet net, List<Experience> trial)
    {
        if (trial.Count == 0) return;
        var returns = new double[trial.Count];
        double future = 0;
        for (int i = trial.Count - 1; i >= 0; i--)
            returns[i] = future = trial[i].Reward + 0.95 * future;

        double baseline = returns.Average();
        net.Lr = 0.003f;
        for (int i = 0; i < trial.Count; i++)
        {
            Experience transition = trial[i];
            double advantage = Math.Clamp(returns[i] - baseline, -4, 4);
            for (int j = 0; j < transition.Probabilities.Length; j++)
            {
                double p = transition.Probabilities[j];
                if (p == 0) continue;
                double logGradient = ((j == transition.Choice ? 1 : 0) - p) / 0.35;
                net.Back(transition.Features[j], (float)(-advantage * logGradient / trial.Count));
            }
        }
        net.Step();
    }
}
