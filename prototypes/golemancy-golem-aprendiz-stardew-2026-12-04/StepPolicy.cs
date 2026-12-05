// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace GolemancyApprentice
{
    internal sealed class StepPolicy
    {
        private const int Vision = 2;
        private const int FactorySteps = 50;
        private static readonly P Center = new(Map.W / 2, Map.H / 2);
        private readonly Random rng = new(4);
        private readonly GolemancyWalkSpike.Mlp net = Program.Factory(FactorySteps, true, Vision, 4);
        private readonly Queue<Point> recent = new();
        private int previous = -1;
        private Point? waypoint, destination;

        public void Reset()
        {
            this.recent.Clear();
            this.previous = -1;
            this.waypoint = this.destination = null;
        }

        public Point Choose(Point at, Point goal, int stopDistance, Func<Point, Tl> readTile, int heading)
        {
            // Translate into the harness grid. Only the Stone golem's vision and the
            // immediate neighbors are populated. No global path feeds the network.
            var map = new Map();
            for (int y = Center.Y - Vision; y <= Center.Y + Vision; y++)
            for (int x = Center.X - Vision; x <= Center.X + Vision; x++)
                map.T[x, y] = readTile(new Point(at.X + x - Center.X, at.Y + y - Center.Y));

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
            }

            P target = Local(goal);
            bool canSeeAccess = visible.Any(p => Distance(p, target) <= stopDistance);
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

        private static int Distance(P a, P b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }
}
