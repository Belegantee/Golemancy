// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace GolemancyApprentice
{
    internal sealed class PoliticaDoEnsaio
    {
        private const int Vision = 2;
        private const int FactorySteps = 50;
        private static readonly P Center = new(Map.W / 2, Map.H / 2);
        private Random rng = new(4);
        private static readonly GolemancyWalkSpike.Mlp fabrica = Program.Factory(FactorySteps, true, Vision, 4);
        private readonly GolemancyWalkSpike.Mlp net = fabrica.Copy();
        private readonly Queue<Point> recent = new();
        private int previous = -1;
        private Point? waypoint, destination;
        // Per-session perception, scoped by location; refreshed whenever the golem looks again.
        private readonly Dictionary<Point, Tl> discovered = new();
        private readonly Dictionary<Point, long> lastSeen = new();
        private long observationTick;
        private const int ObstacleMemorySteps = 300;
        private string location;
        private readonly Dictionary<Point, long> portoes = new();
        private bool passou;
        public bool BuscaConhecida { get; init; }
        public bool Sensor { get; init; }
        public double Peso { get; set; }
        public int Pistas { get; private set; }
        public int Sugestoes { get; private set; }
        public void IniciarTrecho(int seed)
        {
            this.rng = new Random(seed);
            this.passou = false;
            this.Pistas = this.Sugestoes = 0;
        }
        private readonly List<(double[] Base, int[] Sinal, int Escolha)> exemplos = new();
        public void Estudar()
        {
            foreach (var exemplo in this.exemplos)
            {
                double[] p = Inclinar(exemplo.Base, exemplo.Sinal, this.Peso);
                this.Peso = Math.Clamp(this.Peso + 0.08 * (exemplo.Sinal[exemplo.Escolha] -
                    p.Select((v, i) => v * exemplo.Sinal[i]).Sum()), -3, 3);
            }
            this.exemplos.Clear();
        }

        // Cabeça linear adicional no logaritmo da probabilidade. Zero preserva a política inicial.
        private static double[] Inclinar(double[] baseP, int[] sinal, double peso)
        {
            double[] p = baseP.Select((v, i) => v * Math.Exp(peso * sinal[i])).ToArray();
            double soma = p.Sum();
            return p.Select(v => v / soma).ToArray();
        }
        private int guidanceSteps;

        public void ClearMap() { this.portoes.Clear(); this.discovered.Clear(); this.lastSeen.Clear(); this.observationTick = 0; this.location = null; this.Reset(); }
        public void SetLocation(string name)
        {
            if (this.location == name) return;
            this.portoes.Clear(); this.discovered.Clear(); this.lastSeen.Clear(); this.observationTick = 0; this.location = name; this.Reset();
        }

        public void Reset()
        {
            this.recent.Clear();
            this.previous = -1;
            this.waypoint = this.destination = null;
            this.guidanceSteps = 0;
        }

        public Point Choose(Point at, Point goal, int stopDistance, Func<Point, Tl> readTile, int heading,
            Func<Point, bool> portaoVisivel, Point? demonstrado = null)
        {
            // Translate into the harness grid. Only the Stone golem's vision and the
            // immediate neighbors are populated. No global path feeds the network.
            this.Pistas = this.Sugestoes = 0;
            this.observationTick++;
            var map = new Map();
            for (int y = Center.Y - Vision; y <= Center.Y + Vision; y++)
            for (int x = Center.X - Vision; x <= Center.X + Vision; x++)
                {
                Point world = new(at.X + x - Center.X, at.Y + y - Center.Y);
                Tl observed = readTile(world);
                map.T[x, y] = observed;
                this.discovered[world] = observed;
                this.lastSeen[world] = this.observationTick;
                if (this.Sensor)
                {
                    if (portaoVisivel(world)) this.portoes[world] = this.observationTick;
                    else this.portoes.Remove(world);
                }
            }

            var walker = new Walker { Pos = Center, PrevMove = this.previous };
            foreach (Point p in this.recent)
                walker.Push(new P(Center.X + p.X - at.X, Center.Y + p.Y - at.Y));

            P Local(Point p) => new(Center.X + p.X - at.X, Center.Y + p.Y - at.Y);
            Point World(P p) => new(at.X + p.X - Center.X, at.Y + p.Y - Center.Y);
            bool InView(P p) => Math.Abs(p.X - Center.X) <= Vision && Math.Abs(p.Y - Center.Y) <= Vision;

            // Explore from the golem's own side of the obstacle. A visually near
            // edge on the far side of a trellis is not a usable local cue.
            var visible = new HashSet<P> { Center };
            var frontier = new Queue<P>();
            frontier.Enqueue(Center);
            while (frontier.TryDequeue(out P position))
                foreach (P move in Nav.Moves)
                {
                    P next = new(position.X + move.X, position.Y + move.Y);
                    if (InView(next) && map.Pass(next) && visible.Add(next))
                        frontier.Enqueue(next);
                }

            if (this.destination != goal)
            {
                this.destination = goal;
                this.waypoint = null;
                this.guidanceSteps = 0;
            }

            // Only intervene after repeated positions; the network keeps sampling all legal moves.
            if (this.BuscaConhecida && this.recent.Count(p => p == at) >= 3 && this.guidanceSteps == 0)
                this.guidanceSteps = 12;
            Point? hint = this.guidanceSteps > 0 ? this.FindKnownHint(at, goal, stopDistance) : null;
            if (this.guidanceSteps > 0) this.guidanceSteps--;
            P target = Local(hint ?? goal);
            if (hint.HasValue) { this.Sugestoes++; stopDistance = 0; heading = -1; this.waypoint = null; }
            bool canSeeAccess = hint.HasValue || visible.Any(p => Distance(p, target) <= stopDistance);
            if (canSeeAccess)
                this.waypoint = null;
            else
            {
                if (this.waypoint is not Point current || current == at || !visible.Contains(Local(current)))
                {
                    this.waypoint = visible
                        .Where(p => p != Center && Nav.Moves.Any(d => !InView(new P(p.X + d.X, p.Y + d.Y))))
                        .OrderBy(p => Distance(p, target) + 5 * walker.Recent.Count(previous => previous == p))
                        .ThenBy(p => p.Y).ThenBy(p => p.X)
                        .Select(p => (Point?)World(p)).FirstOrDefault();
                }
                if (this.waypoint is Point explore)
                {
                    target = Local(explore);
                    stopDistance = 0;
                    heading = -1;
                }
            }

            // The network still scores every legal direction and staying put.
            var (moves, features) = Senses.Build(map, walker, target, Vision, stopDistance, heading, useStopRange: true);
            float[] probabilities = this.net.Probs(features, Run.PlayTemp);
            double sorteioInicial = this.rng.NextDouble();
            double draw = sorteioInicial;
            int selected = 0;
            while (selected < probabilities.Length - 1 && (draw -= probabilities[selected]) >= 0)
                selected++;

            // O sensor lê apenas portões que entraram na janela e deixa o alvo original intacto.
            // O uso de doubles abaixo só acontece com peso ativo; a referência mantém o sorteio float original.
            Point? portao = this.Sensor && !this.passou && !InView(Local(goal))
                ? this.portoes.Where(kv => this.observationTick - kv.Value <= ObstacleMemorySteps)
                    .OrderBy(kv => Distance(Local(kv.Key), Center)).ThenBy(kv => kv.Key.Y).ThenBy(kv => kv.Key.X)
                    .Select(kv => (Point?)kv.Key).FirstOrDefault() : null;
            Point Proximo(int mov) => mov == Nav.Moves.Length ? at : at + new Point(Nav.Moves[mov].X, Nav.Moves[mov].Y);
            if (portao is Point g && g != at)
            {
                int antes = Distance(Local(g), Center);
                int[] sinal = moves.Select(m => antes - Distance(Local(g), Local(Proximo(m)))).ToArray();
                double[] baseP = Array.ConvertAll(probabilities, v => (double)v);
                if (demonstrado is Point rotulo)
                    this.exemplos.Add((baseP, sinal, moves.FindIndex(m => Proximo(m) == rotulo)));
                if (this.Peso != 0)
                {
                    this.Pistas++;
                    double[] p = Inclinar(baseP, sinal, this.Peso);
                    double sorteio = sorteioInicial;
                    selected = 0;
                    while (selected < p.Length - 1 && (sorteio -= p[selected]) >= 0) selected++;
                }
            }
            if (demonstrado is Point professor)
                selected = moves.FindIndex(m => Proximo(m) == professor);
            int direction = moves[selected];
            if (direction < Nav.Moves.Length)
            {
                this.previous = direction;
                at += new Point(Nav.Moves[direction].X, Nav.Moves[direction].Y);
            }
            if (this.portoes.ContainsKey(at)) this.passou = true;
            this.recent.Enqueue(at);
            if (this.recent.Count > 20)
                this.recent.Dequeue();
            return at;
        }

        // Unknown tiles are tentative open space. Bounds prevent unbounded searches.
        // A new observation always replaces stale data, including a newly built gate.
        private Point? FindKnownHint(Point start, Point goal, int stopDistance)
        {
            int minX = Math.Min(start.X, goal.X) - 12, maxX = Math.Max(start.X, goal.X) + 12;
            int minY = Math.Min(start.Y, goal.Y) - 12, maxY = Math.Max(start.Y, goal.Y) + 12;
            var queue = new Queue<Point>();
            var parent = new Dictionary<Point, Point> { [start] = start };
            queue.Enqueue(start);
            Point? found = null;
            while (queue.Count > 0 && parent.Count <= 8000)
            {
                Point p = queue.Dequeue();
                if (Math.Abs(p.X - goal.X) + Math.Abs(p.Y - goal.Y) <= stopDistance) { found = p; break; }
                foreach (P move in Nav.Moves)
                {
                    Point n = new(p.X + move.X, p.Y + move.Y);
                    if (n.X < minX || n.X > maxX || n.Y < minY || n.Y > maxY || parent.ContainsKey(n)) continue;
                    if (this.discovered.TryGetValue(n, out Tl tile) &&
                        (tile == Tl.Water || (tile == Tl.Block && this.lastSeen.TryGetValue(n, out long seen)
                        && this.observationTick - seen <= ObstacleMemorySteps))) continue;
                    parent[n] = p; queue.Enqueue(n);
                }
            }
            if (found is not Point cursor || cursor == start) return null;
            while (parent[cursor] != start) cursor = parent[cursor];
            return cursor;
        }

        private static int Distance(P a, P b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }
}
