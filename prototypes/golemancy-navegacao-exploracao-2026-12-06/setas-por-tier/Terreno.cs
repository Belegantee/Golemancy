// PROTOTYPE - NOT FOR PRODUCTION
using Microsoft.Xna.Framework;
using GolemancyWalkSpike;

namespace Setas;

internal sealed class Terreno
{
    public static readonly Point[] Passos = Nav.Moves.Select(m => new Point(m.X, m.Y)).Append(Point.Zero).ToArray();
    public Point Inicio { get; }
    public Point Fim { get; }
    public Point? Saida { get; }
    public Point? Exterior { get; }
    public string Nome { get; }
    public int Giro { get; }
    private readonly HashSet<Point> piso = new();
    private readonly Dictionary<Point, Dictionary<Point, int>> distancias = new();

    public Terreno(string nome, int desvio, int giro, bool beco = false)
    {
        Nome = nome;
        Giro = giro;
        Point G(int x, int y)
        {
            for (int i = 0; i < giro; i++) (x, y) = (28 - y, x);
            return new Point(x, y);
        }
        Inicio = G(4, 5);
        Fim = G(4, 15);
        for (int y = 1; y <= 18; y++)
        for (int x = 1; x <= 25; x++) piso.Add(G(x, y));
        if (desvio == 0) return;
        int parede = 4 + desvio;
        for (int x = 1; x <= parede; x++) piso.Remove(G(x, 12));
        for (int y = 1; y <= 12; y++) piso.Remove(G(parede, y));
        Saida = G(parede, beco ? 2 : 5);
        piso.Add(Saida.Value);
        Exterior = G(parede+1, beco ? 2 : 5);
        if (beco)
        {
            // Um corredor comprido na direção da parede termina fechado.
            for (int x = 6; x < parede; x++)
            {
                piso.Remove(G(x, 4));
                piso.Remove(G(x, 6));
            }
        }
    }

    public bool Livre(Point p) => piso.Contains(p);
    public Tl Ler(Point p) => Livre(p) ? Tl.Grass : Tl.Block;

    // Acesso exclusivo do orçamento, do professor simulado e da medição.
    public Dictionary<Point, int> Custos(Point objetivo)
    {
        if (distancias.TryGetValue(objetivo, out var antigos)) return antigos;
        var d = new Dictionary<Point, int> { [objetivo] = 0 };
        var fila = new Queue<Point>();
        fila.Enqueue(objetivo);
        while (fila.TryDequeue(out var p))
        {
            foreach (Point passo in Passos.Take(4))
            {
                Point v = p + passo;
                if (Livre(v) && d.TryAdd(v, d[p] + 1)) fila.Enqueue(v);
            }
        }
        distancias[objetivo] = d;
        return d;
    }
}
