// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace Comparacao;

internal sealed class Fazenda
{
    // Ordem de FindWalkAccess no mod. A busca é só para a escolha do ponto de ação e o orçamento.
    private static readonly Point[] direcoes = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
    private const int Lado = 28;
    private readonly Dictionary<Point, Tl> chao = new();
    private readonly HashSet<Point> portoes = new();
    public Point Inicio { get; }
    public Point Agua { get; }
    public Point Canteiro { get; }
    public Point? NovaAbertura { get; }

    public Fazenda(string caso, int giro, int dia)
    {
        Point Girar(int x, int y)
        {
            for (int i = 0; i < giro; i++) (x, y) = (Lado - y, x);
            return new Point(x, y);
        }
        Inicio = Girar(4, 3);
        Agua = Girar(4, 2);
        Canteiro = Girar(4, 13);
        for (int y = 1; y <= 17; y++)
        for (int x = 1; x <= 23; x++)
            chao[Girar(x, y)] = Tl.Grass;
        if (caso != "livre")
        {
            int parede = 4 + (caso switch { "L16" => 16, "L10" => 10, "aula" => 2, _ => 4 });
            for (int x = 1; x <= parede; x++) chao[Girar(x, 9)] = Tl.Block;
            for (int y = 1; y <= 9; y++) chao[Girar(parede, y)] = Tl.Block;
            bool mudou = dia >= 2;
            if (!(mudou && (caso == "troca" || caso == "fechado")))
            {
                chao[Girar(parede, 3)] = Tl.Grass;
                portoes.Add(Girar(parede, 3));
            }
            if (mudou && (caso == "troca" || caso == "atalho"))
            {
                NovaAbertura = Girar(4, 9);
                chao[NovaAbertura.Value] = Tl.Grass;
                if (caso == "troca") portoes.Add(NovaAbertura.Value);
            }
        }
        chao[Agua] = Tl.Block; // ReadWalkTile agrupa água e demais bloqueios.
        chao[Canteiro] = Tl.Crop;
    }

    public Tl Ler(Point p) => chao.GetValueOrDefault(p, Tl.Block);
    public bool Portao(Point p) => portoes.Contains(p);
    public bool Passa(Point p) => Ler(p) != Tl.Block;
    public static int Dist(Point a, Point b) => Math.Abs(a.X-b.X) + Math.Abs(a.Y-b.Y);

    public (Point Alvo, int Custo)? Acesso(Point inicio, Point tarefa)
    {
        var fila = new Queue<(Point P, int Custo)>();
        var vistos = new HashSet<Point> { inicio };
        fila.Enqueue((inicio, 0));
        while (fila.TryDequeue(out var atual))
        {
            if (Dist(atual.P, tarefa) <= 1 && Passa(atual.P)) return atual;
            foreach (Point d in direcoes)
            {
                Point p = atual.P + d;
                if (Passa(p) && vistos.Add(p)) fila.Enqueue((p, atual.Custo + 1));
            }
        }
        return null;
    }
}
