// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace Progressao;

/// <summary>
/// A fazenda de teste, no desenho do ensaio do PR 17: a água e a casa ficam num canto cercado em L, e o canteiro fica
/// do lado de fora, ao sul. O portão fica na parede leste do L, a 4, 10 ou 16 casas do canto.
/// </summary>
internal sealed class Fazenda
{
    private static readonly Point[] direcoes = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
    private const int Lado = 28;
    private readonly Dictionary<Point, Tl> chao = new();
    private readonly HashSet<Point> passagens = new();
    public Point Inicio { get; private set; }
    public Point Agua { get; private set; }
    public List<Point> Canteiro { get; } = new();
    public HashSet<Point> CanteiroSet { get; private set; }
    public IReadOnlyCollection<Point> Passagens => this.passagens;

    /// <param name="caso">livre; L4, L10, L16 (cerca em L, portão a 4, 10 ou 16 casas); troca10, troca16 (a partir de
    /// <paramref name="diaTroca"/> o portão antigo fecha e abre outro mais perto do canteiro); atalho16 (a partir de
    /// <paramref name="diaTroca"/> abre um buraco na cerca bem em frente ao canteiro, e o portão antigo continua).</param>
    public Fazenda(string caso, int giro, int dia, int diaTroca = 5)
    {
        if (caso.StartsWith("duploU")) { this.DuploU(caso.EndsWith("+"), giro, caso.Contains("portao") && dia >= diaTroca); this.CanteiroSet = this.Canteiro.ToHashSet(); return; }
        Point G(int x, int y) { for (int i = 0; i < giro; i++) (x, y) = (Lado - y, x); return new Point(x, y); }
        this.Inicio = G(4, 3);
        this.Agua = G(4, 2);
        for (int y = 1; y <= 17; y++) for (int x = 1; x <= 23; x++) this.chao[G(x, y)] = Tl.Grass;
        if (caso != "livre")
        {
            int parede = 4 + int.Parse(new string(caso.Where(char.IsDigit).ToArray()));
            for (int x = 1; x <= parede; x++) this.chao[G(x, 9)] = Tl.Block;
            for (int y = 1; y <= 9; y++) this.chao[G(parede, y)] = Tl.Block;
            bool mudou = dia >= diaTroca;
            Point antigo = G(parede, 3), novo = G(parede, 7), buraco = G(5, 9);
            Point aberto = caso.StartsWith("troca") && mudou ? novo : antigo;
            this.chao[aberto] = Tl.Grass;
            this.passagens.Add(aberto);
            if (caso.StartsWith("atalho") && mudou) { this.chao[buraco] = Tl.Grass; this.passagens.Add(buraco); }
        }
        this.chao[this.Agua] = Tl.Block;   // água conta como bloqueio para andar (ReadWalkTile)
        // canteiro 8x5 ao sul da cerca
        for (int y = 11; y <= 15; y++) for (int x = 2; x <= 9; x++) { Point p = G(x, y); this.chao[p] = Tl.Crop; this.Canteiro.Add(p); }
        this.CanteiroSet = this.Canteiro.ToHashSet();
    }

    /// <summary>
    /// O "problema do duplo U" (desenho do usuário, 2026-12-08): dois cercados em U, um em cima do outro, com uma rua
    /// entre eles. A água e a casa ficam no de cima, que abre para cima; o canteiro fica no de baixo, que abre para baixo.
    /// O caminho certo sai por cima, contorna tudo pela lateral e entra por baixo (umas 65 casas), com o canteiro a umas
    /// 17 casas em linha reta. <paramref name="obstaculos"/> põe pedras na rua e nas laterais.
    /// </summary>
    private void DuploU(bool obstaculos, int giro, bool portoesNovos = false)
    {
        const int L = 41;
        Point G(int x, int y) { for (int i = 0; i < giro; i++) (x, y) = (L - y, x); return new Point(x, y); }
        for (int y = 1; y <= 40; y++) for (int x = 1; x <= 30; x++) this.chao[G(x, y)] = Tl.Grass;
        void Cerca(int topo, int baixo, int portaoY)
        {
            for (int x = 4; x <= 16; x++) { this.chao[G(x, topo)] = Tl.Block; this.chao[G(x, baixo)] = Tl.Block; }
            for (int y = topo; y <= baixo; y++) { this.chao[G(4, y)] = Tl.Block; this.chao[G(16, y)] = Tl.Block; }
            Point portao = G(10, portaoY);
            this.chao[portao] = Tl.Grass;
            this.passagens.Add(portao);
        }
        Cerca(4, 14, 4);     // U de cima: abre para cima
        Cerca(25, 37, 37);   // U de baixo: abre para baixo
        // duploUportao (segundo desenho do usuário): a partir de diaTroca o jogador põe um portão embaixo do U de cima e
        // outro em cima do U de baixo, um de frente para o outro; o caminho cai de umas 65 casas para umas 20
        if (portoesNovos) foreach (Point p in new[] { G(10, 14), G(10, 25) }) { this.chao[p] = Tl.Grass; this.passagens.Add(p); }
        if (obstaculos)
            foreach (var (x, y) in new[] { (18, 8), (17, 13), (19, 13), (8, 19), (9, 20), (12, 19), (13, 21), (18, 22), (17, 30), (19, 31), (2, 18), (3, 30), (7, 2), (13, 2), (8, 39), (12, 39) })
                this.chao[G(x, y)] = Tl.Block;
        this.Inicio = G(6, 12);
        this.Agua = G(5, 13);
        this.chao[this.Agua] = Tl.Block;
        for (int y = 29; y <= 33; y++) for (int x = 6; x <= 13; x++) { Point p = G(x, y); this.chao[p] = Tl.Crop; this.Canteiro.Add(p); }
    }

    /// <summary>O baú (ensaio 5). Bloqueia o andar, como no jogo.</summary>
    public Point Bau { get; private set; }

    /// <summary>As lavouras separadas (ensaio 5): cada uma é um grupo de terra arada colada.</summary>
    public List<List<Point>> Lavouras { get; } = new();

    private Fazenda() { }

    /// <summary>
    /// Ensaio 5, "o Cobre organiza o serviço": campo aberto, casa (onde mora o balde), água e baú num canto, e duas
    /// lavouras de 6x4. <paramref name="longe"/>: a segunda fica 16 casas depois da primeira; senão, 2 casas.
    /// </summary>
    public static Fazenda DuasLavouras(bool longe, int giro)
    {
        const int L = 45;
        Point G(int x, int y) { for (int i = 0; i < giro; i++) (x, y) = (L - y, x); return new Point(x, y); }
        var f = new Fazenda();
        for (int y = 1; y <= 30; y++) for (int x = 1; x <= 44; x++) f.chao[G(x, y)] = Tl.Grass;
        f.Inicio = G(4, 4);
        f.Agua = G(4, 8);
        f.Bau = G(8, 4);
        f.chao[f.Agua] = Tl.Block;
        f.chao[f.Bau] = Tl.Block;
        foreach (int x0 in new[] { 10, longe ? 32 : 18 })
        {
            var lav = new List<Point>();
            for (int y = 14; y <= 17; y++) for (int x = x0; x < x0 + 6; x++) { Point p = G(x, y); f.chao[p] = Tl.Crop; lav.Add(p); f.Canteiro.Add(p); }
            f.Lavouras.Add(lav);
        }
        f.CanteiroSet = f.Canteiro.ToHashSet();
        return f;
    }

    public Tl Ler(Point p) => this.chao.GetValueOrDefault(p, Tl.Block);
    public bool Passa(Point p) => this.Ler(p) != Tl.Block;
    public bool Passagem(Point p) => this.passagens.Contains(p);
    public static int Dist(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    /// <summary>Busca de acesso do mod (só viabilidade e orçamento): o tile vizinho alcançável mais perto e o custo.</summary>
    public (Point Alvo, int Custo)? Acesso(Point inicio, Point tarefa)
    {
        var fila = new Queue<(Point P, int Custo)>();
        var vistos = new HashSet<Point> { inicio };
        fila.Enqueue((inicio, 0));
        while (fila.TryDequeue(out var a))
        {
            if (Dist(a.P, tarefa) == 1 && this.Passa(a.P)) return a;
            foreach (Point d in direcoes) { Point p = a.P + d; if (this.Passa(p) && vistos.Add(p)) fila.Enqueue((p, a.Custo + 1)); }
        }
        return null;
    }

    /// <summary>O menor caminho até perto de <paramref name="para"/> (o que o jogador anda com o golem atrás, na aula).</summary>
    public List<Point> Caminho(Point de, Point para)
    {
        var pai = new Dictionary<Point, Point> { [de] = de };
        var fila = new Queue<Point>(); fila.Enqueue(de);
        while (fila.TryDequeue(out Point a))
        {
            if (Dist(a, para) <= 1) { var r = new List<Point>(); for (Point c = a; c != de; c = pai[c]) r.Add(c); r.Add(de); r.Reverse(); return r; }
            foreach (Point d in direcoes) { Point p = a + d; if (this.Passa(p) && !pai.ContainsKey(p)) { pai[p] = a; fila.Enqueue(p); } }
        }
        return new();
    }
}
