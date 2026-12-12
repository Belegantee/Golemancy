// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace GolemancyApprentice
{
    internal sealed class StepPolicy
    {
        public const int Vision = 2;
        private const int FactorySteps = 50;
        private static readonly P Center = new(Map.W / 2, Map.H / 2);
        private readonly Random rng = new(4);
        private GolemancyWalkSpike.Mlp net = Program.Factory(FactorySteps, true, Vision, 4);
        private readonly Queue<Point> recent = new();
        private int previous = -1;
        private Point? waypoint, destination;

        public void Reset()
        {
            this.recent.Clear();
            this.previous = -1;
            this.waypoint = this.destination = null;
        }

        /// <summary>Back to the factory brain (a new save, or the debug reset): the steps learned from a player are per save.</summary>
        public void ResetNet() => this.net = Program.Factory(FactorySteps, true, Vision, 4);

        /// <summary>Imitation of your steps (2026-12-10): one pass over these samples, like the walk spike's E4.</summary>
        public void Learn(List<Sample> samples, int epochs)
        {
            if (samples.Count > 0) Train.Fit(this.net, samples, epochs, this.rng);
        }

        public Point Choose(Point at, Point goal, int stopDistance, Func<Point, Tl> readTile, int heading)
        {
            if (this.destination != goal)
            {
                this.destination = goal;
                this.waypoint = null;
            }
            var (moves, features) = this.Sense(at, goal, stopDistance, readTile, heading, this.recent, this.previous, ref this.waypoint);

            // The network still scores every legal direction and staying put.
            float[] probabilities = this.net.Probs(features, Run.PlayTemp);
            double draw = this.rng.NextDouble();
            int selected = 0;
            while (selected < probabilities.Length - 1 && (draw -= probabilities[selected]) >= 0)
                selected++;

            int direction = moves[selected];
            if (direction < Nav.Moves.Length)
            {
                this.previous = direction;
                at += new Point(Nav.Moves[direction].X, Nav.Moves[direction].Y);
            }
            this.recent.Enqueue(at);
            if (this.recent.Count > 20)
                this.recent.Dequeue();
            return at;
        }

        /// <summary>
        /// What the step net sees from <paramref name="at"/>: the legal moves and their features. Used for the golem's own
        /// steps and, with no waypoint kept, to turn one of your steps into a lesson (the same eyes on both sides).
        /// </summary>
        public (List<int> moves, List<float[]> features) Sense(Point at, Point goal, int stopDistance, Func<Point, Tl> readTile, int heading,
            IEnumerable<Point> recentSteps, int previousMove, ref Point? keptWaypoint)
        {
            // Translate into the harness grid. Only the vision window and the
            // immediate neighbors are populated. No global path feeds the network.
            var map = new Map();
            for (int y = Center.Y - Vision; y <= Center.Y + Vision; y++)
            for (int x = Center.X - Vision; x <= Center.X + Vision; x++)
                map.T[x, y] = readTile(new Point(at.X + x - Center.X, at.Y + y - Center.Y));

            var walker = new Walker { Pos = Center, PrevMove = previousMove };
            foreach (Point p in recentSteps)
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

            P target = Local(goal);
            bool canSeeAccess = visible.Any(p => Distance(p, target) <= stopDistance);
            if (canSeeAccess)
                keptWaypoint = null;
            else
            {
                if (keptWaypoint is not Point current || current == at || !visible.Contains(Local(current)))
                {
                    keptWaypoint = visible
                        .Where(p => p != Center && Nav.Moves.Any(d => !InView(new P(p.X + d.X, p.Y + d.Y))))
                        .OrderBy(p => Distance(p, target) + 5 * walker.Recent.Count(previous => previous == p))
                        .ThenBy(p => p.Y).ThenBy(p => p.X)
                        .Select(p => (Point?)World(p)).FirstOrDefault();
                }
                if (keptWaypoint is Point explore)
                {
                    target = Local(explore);
                    stopDistance = 0;
                    heading = -1;
                }
            }
            return Senses.Build(map, walker, target, Vision, stopDistance, heading, useStopRange: true);
        }

        private static int Distance(P a, P b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }
}
