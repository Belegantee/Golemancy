// PROTOTYPE - NOT FOR PRODUCTION
using System.Text.Json;
using GolemancyApprentice;
using Microsoft.Xna.Framework;

namespace GolemancyDayReplay;

internal sealed record ReplaySoil(int X, int Y, bool Dry, bool Ripe, bool HasCrop);
internal sealed record ReplayPoint(int X, int Y);
internal sealed record ReplayAction(int Start, int End, Act Act, Point Target, Point StandingAt,
    bool Succeeded, int Water, int Bag, int Spilled, int Watered, int Harvested);
internal sealed record ImportedFarm(int StartX, int StartY, string[] Map, List<ReplaySoil> Soil, List<ReplayPoint> Chests)
{
    public Act[] Unlocked { get; set; }
    public Point[] WaterTiles { get; private set; }
    public HashSet<Point> WaterSet { get; private set; }
    public Point[] ChestTiles => this.Chests.Select(p => new Point(p.X, p.Y)).ToArray();

    public void IndexWater()
    {
        var tiles = new List<Point>();
        for (int y = 0; y < this.Map.Length; y++)
        for (int x = 0; x < this.Map[y].Length; x++)
            if (this.Map[y][x] == '~') tiles.Add(new Point(x, y));
        this.WaterTiles = tiles.ToArray();
        this.WaterSet = tiles.ToHashSet();
    }

    public char TileAt(Point p) => p.Y >= 0 && p.Y < this.Map.Length && p.X >= 0 && p.X < this.Map[p.Y].Length
        ? this.Map[p.Y][p.X] : '#';
}

internal sealed record ImportedBrain(Mlp Net, List<string> Unlocked);

internal static class ReplaySavedDay
{
    public static int Run(string[] args)
    {
        if (args.Length != 5)
            throw new ArgumentException("Use --replay-dia6 mapa.json cerebro.json pasta-saida sementes");
        var json = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var map = JsonSerializer.Deserialize<ImportedFarm>(File.ReadAllText(args[1]), json);
        var brain = JsonSerializer.Deserialize<ImportedBrain>(File.ReadAllText(args[2]), json);
        int seeds = int.Parse(args[4]);
        if (seeds < 1 || brain.Net.F != Features.Count || brain.Net.H != 16
            || brain.Net.W1.Length != brain.Net.F * brain.Net.H
            || brain.Net.B1.Length != brain.Net.H || brain.Net.W2.Length != brain.Net.H)
            throw new InvalidDataException("Cérebro ou quantidade de sementes incompatível.");
        map.Unlocked = brain.Unlocked.Select(a => Enum.Parse<Act>(a)).ToArray();
        map.IndexWater();

        Directory.CreateDirectory(args[3]);
        using var summary = new StreamWriter(new FileStream(Path.Combine(args[3], "resumo.csv"), FileMode.CreateNew));
        summary.WriteLine("semente,regas,colheitas,id_as_fontes,agua_descartada,ticks_ate_fim,ticks_ate_completar,erros_percurso");
        for (int index = 0; index < seeds; index++)
        {
            int seed = 12345 + index;
            var day = new FarmDay(map);
            Result result = day.Run(brain.Net, seed, record: false).Result;
            summary.WriteLine(FormattableString.Invariant($"{seed},{result.Watered},{result.Harvested},{result.Trips},{result.Spilled},{result.Ticks},{result.CompletionTicks},{result.FailedWalks}"));
            if (day.ActionLog.Count(a => a.Act == Act.Harvest && a.Succeeded) != result.Harvested
                || day.ActionLog.Count(a => a.Act == Act.Water && a.Succeeded) != result.Watered
                || day.ActionLog.Count(a => a.Act == Act.Refill && a.Succeeded) != result.Trips
                || day.ActionLog.Any(a => a.Water is < 0 or > 8 || a.Bag is < 0 or > 10))
                throw new InvalidOperationException("Log inconsistente.");

            if (index == 0)
            {
                using var trace = new StreamWriter(new FileStream(Path.Combine(args[3], "acoes-semente-12345.csv"), FileMode.CreateNew));
                trace.WriteLine("tick_inicio,tick_fim,acao,alvo_x,alvo_y,golem_x,golem_y,sucesso,agua_maos,bolsa,descarte,regadas,colhidas");
                foreach (ReplayAction a in day.ActionLog)
                    trace.WriteLine(FormattableString.Invariant($"{a.Start},{a.End},{a.Act},{a.Target.X},{a.Target.Y},{a.StandingAt.X},{a.StandingAt.Y},{a.Succeeded},{a.Water},{a.Bag},{a.Spilled},{a.Watered},{a.Harvested}"));
            }
        }
        return 0;
    }
}
