// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace Setas;

internal sealed class Passada
{
    public readonly Queue<Point> Recentes = new();
    public int Anterior = -1;
    public Point? UltimoGargalo;
    public void Registrar(Terreno mapa, Point p, int direcao)
    {
        if (direcao < 4) Anterior = direcao;
        Recentes.Enqueue(p);
        if (Recentes.Count > 20) Recentes.Dequeue();
        if (Visao.Gargalo(p, v => !mapa.Livre(v))) UltimoGargalo = p;
    }
}

internal sealed class Cerebro
{
    public const int Entradas = 16;
    public const double ParcelaOriginal = 0.12;
    private static readonly P Centro = new(Map.W/2, Map.H/2);
    private readonly Mlp fabrica = GolemancyWalkSpike.Program.Factory(50,true,2,4);
    private readonly double[] pesos = new double[Entradas];
    internal record Avaliacao(List<int> Movimentos, float[] Base, double[][] EntradasNovas);

    public Avaliacao Avaliar(Terreno mundo, Visao visao, Point at, Point alvo, Passada passos,
        Perfil perfil, string modo)
    {
        var chao = new Map();
        for (int y = -2; y <= 2; y++)
        for (int x = -2; x <= 2; x++) chao.T[Centro.X+x,Centro.Y+y] = mundo.Ler(at + new Point(x,y));
        var walker = new Walker { Pos = Centro, PrevMove = passos.Anterior };
        P Local(Point p) => new(Centro.X+p.X-at.X, Centro.Y+p.Y-at.Y);
        foreach (Point p in passos.Recentes) walker.Push(Local(p));
        var (moves, features) = Senses.Build(chao, walker, Local(alvo), 2, 0, -1, true);
        var baseP = fabrica.Probs(features, Run.PlayTemp);
        Seta[] setas = modo == "sem" ? Array.Empty<Seta>() : visao.Ler(at, alvo, passos.UltimoGargalo, perfil);
        var entradas = new double[moves.Count][];
        for (int i = 0; i < moves.Count; i++)
        {
            var f = entradas[i] = new double[Entradas];
            Point d = Terreno.Passos[moves[i]];
            for (int j = 0; j < setas.Length; j++)
            {
                var s = setas[j];
                double alinhamento = s.X*d.X+s.Y*d.Y;
                double alcance = modo == "completo" ? Math.Min(s.Comprimento/18,1) : 0;
                int k = 8*j;
                f[k] = alinhamento;
                f[k+1] = alinhamento*alcance;
                f[k+2] = s.Gargalo ? alinhamento : 0;
                f[k+3] = f[k+2]*alcance;
                f[k+4] = alinhamento*features[i][11]; // candidato revisitado
                f[k+5] = alinhamento*features[i][12]; // segue em frente
                f[k+6] = alinhamento*features[i][4];  // acordo com destino direto
                f[k+7] = alinhamento*features[i][7];  // alvo ou borda alcançável na janela curta
            }
        }
        return new(moves, baseP, entradas);
    }

    private double[] Distribuicao(Avaliacao a, double[] preferencias)
    {
        var notas = new double[a.Base.Length];
        for (int i = 0; i < notas.Length; i++)
        {
            double extra = 0;
            for (int k = 0; k < Entradas; k++) extra += pesos[k]*a.EntradasNovas[i][k];
            notas[i] = Math.Log(Math.Max(1e-30,a.Base[i])) + extra + (preferencias?[a.Movimentos[i]] ?? 0);
        }
        double max = notas.Max();
        var p = notas.Select(x => Math.Exp(x-max)).ToArray();
        double soma = p.Sum();
        for (int i=0; i<p.Length; i++) p[i] /= soma;
        return p;
    }

    public void TreinarSetas(Avaliacao a, int professor)
    {
        var p = Distribuicao(a,null);
        int escolhido = a.Movimentos.IndexOf(professor);
        if (escolhido < 0) throw new Exception("Demonstração impossível");
        for (int k=0; k<Entradas; k++)
        {
            double esperado = 0;
            for (int i=0; i<p.Length; i++) esperado += p[i]*a.EntradasNovas[i][k];
            pesos[k] += 0.055*(a.EntradasNovas[escolhido][k]-esperado-0.0005*pesos[k]);
        }
    }

    public double[] Chances(Avaliacao a, double[] pref)
    {
        var p = Distribuicao(a,pref);
        return p.Select((v,i) => ParcelaOriginal*a.Base[i]+(1-ParcelaOriginal)*v).ToArray();
    }

    public int Escolher(Avaliacao a, double[] preferencias, double sorteio)
    {
        var p = Distribuicao(a,preferencias);
        for (int i=0; i<p.Length; i++)
        {
            double chance = ParcelaOriginal*a.Base[i]+(1-ParcelaOriginal)*p[i];
            if ((sorteio -= chance) < 0 || i+1 == p.Length) return a.Movimentos[i];
        }
        throw new Exception("Sem candidato");
    }

    public double ChanceDuranteAula(Avaliacao a, double[] preferencias, int mov) =>
        Distribuicao(a,preferencias)[a.Movimentos.IndexOf(mov)];

    public float[] ProvaDaBase()
    {
        var rng = new Random(731);
        return Enumerable.Range(0,64).Select(_ => fabrica.Score(Enumerable.Range(0,Senses.F)
            .Select(k => (float)(2*rng.NextDouble()-1)).ToArray())).ToArray();
    }
}

internal sealed class Lembrancas
{
    private readonly Dictionary<(Point,Point),double[]> preferencias = new();
    public double[] Ler(Point p, Point alvo) => preferencias.GetValueOrDefault((p,alvo));
    public void Corrigir(Point p, Point alvo, int mov, double chance)
    {
        if (!preferencias.TryGetValue((p,alvo),out var v)) preferencias[(p,alvo)] = v = new double[5];
        // Aproxima pela metade a distância até 95% nas chances relativas do passo ensinado.
        // O sorteio final ainda mistura 12% da distribuição da rede original.
        double q = Math.Clamp(chance,1e-15,1-1e-15);
        v[mov] += 0.5*Math.Max(0,Math.Log(19)-Math.Log(q/(1-q)));
    }

    public void Aprender(IEnumerable<(Point P,int Movimento)> passos, Point alvo)
    {
        // Última saída de cada casa: descarta voltas fechadas de um trecho bem-sucedido.
        var caminho = passos.ToList();
        var ultima = new Dictionary<Point,int>();
        for (int i=0; i<caminho.Count; i++) ultima[caminho[i].P] = i;
        for (int i=0; i<caminho.Count; i++)
        {
            i = ultima[caminho[i].P];
            var (p,mov) = caminho[i];
            if (!preferencias.TryGetValue((p,alvo),out var v)) preferencias[(p,alvo)] = v = new double[5];
            for (int j=0; j<v.Length; j++) v[j] *= 0.85;
            v[mov] = Math.Min(18, v[mov]+5);
        }
    }
}
