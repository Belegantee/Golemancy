// PROTOTYPE - NOT FOR PRODUCTION
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace Progressao;

/// <summary>
/// O que cada tier sabe fazer no andar e no regar (quick spec golem-activities-and-tiers, Progressão, 2026-12-08).
/// Números de velocidade, água e área: hipóteses para o ensaio, a conferir com as ferramentas do jogo.
/// </summary>
internal sealed record Tier(string Nome, int Nivel, int Visao, double Velocidade, int Agua, int Largura, int Comprimento,
    bool AchaSozinho, bool LembraCaminho, bool AtualizaPortao, bool Atalhos, int Limiar)
{
    public static readonly Tier[] Todos =
    {
        //            nome     nív vis vel   água larg comp  acha   lembra atualiza atalhos estranha
        new("Pedra",  0, 2, 1.00,  8, 1, 1, false, false, false, false,  6),
        new("Cobre",  1, 3, 1.15, 11, 1, 3, true,  false, false, false,  4),
        new("Ferro",  2, 4, 1.30, 14, 1, 5, true,  true,  false, false,  3),
        new("Ouro",   3, 6, 1.45, 17, 3, 3, true,  true,  true,  false,  2),
        new("Irídio", 4, 8, 1.60, 20, 3, 6, true,  true,  true,  true,   1),
    };
}

/// <summary>Como terminou um trecho de caminhada.</summary>
internal enum FimTrecho { Chegou, Perdido, PediuAjuda }

/// <summary>O que o golem faz quando se perde (teste "pedir ajuda", 2026-12-08).</summary>
internal enum Socorro
{
    /// <summary>Como o tier faz hoje: Pedra se perde três vezes, senta e chama; do Cobre em diante tateia a cerca.</summary>
    Atual,
    /// <summary>Tateia a cerca ("se vira"), mesmo sendo Pedra.</summary>
    Tatear,
    /// <summary>Para e pede ajuda na hora; o jogador vem e mostra o caminho com ele seguindo.</summary>
    Pedir,
    /// <summary>Tateia primeiro; se mesmo assim não acha, para e pede ajuda.</summary>
    TatearEPedir,
}

/// <summary>Um caminho lembrado; serve nos dois sentidos. Duas falhas seguidas e ele deixa de confiar nele.</summary>
internal sealed class Trilha
{
    public List<Point> Pontos { get; init; } = new();
    public int Falhas { get; set; }
    public bool Propria { get; init; }
}

/// <summary>Um golem: a rede de passo de fábrica (a mesma em todos), o tier atual e a memória, que sobrevive à evolução.</summary>
internal sealed class Golem
{
    private static readonly P Centro = new(Map.W / 2, Map.H / 2);
    private static readonly Point[] Dirs = { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };
    // todo golem sai da mesma fábrica (Spike 4, visão 2, como o mod instalado); a evolução não troca os pesos
    private static readonly Mlp Fabrica = Program.Factory(50, true, 2, 4);
    private readonly Mlp rede = Fabrica.Copy();

    public static Action<string> Log;
    public Tier Tier { get; set; }
    /// <summary>Passagens que ele conhece (mostradas pelo jogador ou achadas por ele) e acredita estarem abertas.</summary>
    public HashSet<Point> Passagens { get; } = new();
    /// <summary>Tudo o que ele já viu da fazenda (só é usado do Ferro em diante, que planeja pelo que lembra).</summary>
    public Dictionary<Point, Tl> Lembrado { get; } = new();

    // registro do dia
    public int Hesitou, Lembrou, Tateou, AchouSozinho, ViuFechado, Experimentou;
    /// <summary>Passagens que ele cruzou hoje.</summary>
    public HashSet<Point> Cruzou { get; } = new();
    /// <summary>Em quantos dias ele viu cada passagem aberta fora do caminho que usa ("isso é estranho"; conta uma vez por dia).</summary>
    private readonly Dictionary<Point, int> estranhou = new();
    private readonly HashSet<Point> estranhouHoje = new();

    private Random rng = new(1);
    private readonly Queue<Point> recentes = new();
    private int anterior = -1;
    private Point? explorar;

    public Golem(Tier tier) => this.Tier = tier;

    /// <summary>O que ele faz quando se perde.</summary>
    public Socorro Socorro { get; set; }
    private bool PodeTatear => this.Tier.AchaSozinho || this.Socorro is Socorro.Tatear or Socorro.TatearEPedir;
    public bool Pede => this.Socorro is Socorro.Pedir or Socorro.TatearEPedir;

    /// <summary>
    /// O jogador atendeu o pedido: ele anda na frente pelo <paramref name="caminho"/> e o golem segue. A mira é o jogador
    /// (duas casas à frente de onde o golem está no caminho); a rede escolhe cada passo. Devolve se chegou e quantos passos deu.
    /// </summary>
    public (bool Chegou, int Passos) Seguir(Fazenda f, List<Point> caminho, ref Point posicao)
    {
        Point at = posicao;
        this.recentes.Clear(); this.anterior = -1; this.explorar = null;
        int idx = 0, passos = 0, limite = 3 * caminho.Count + 30;
        while (at != caminho[^1] && passos < limite)
        {
            for (int k = idx; k < caminho.Count && k <= idx + 3; k++) if (Fazenda.Dist(at, caminho[k]) <= 1) idx = k;
            Point jogador = caminho[Math.Min(caminho.Count - 1, idx + 2)];
            Point prox = this.Passo(at, jogador, f.Ler);
            if (!f.Passa(prox) || Fazenda.Dist(at, prox) > 1) throw new Exception("Passo ilegal.");
            passos++;
            this.recentes.Enqueue(prox); if (this.recentes.Count > 20) this.recentes.Dequeue();
            at = prox;
            if (f.Passagem(at)) this.Cruzou.Add(at);
        }
        posicao = at;
        return (at == caminho[^1], passos);
    }

    public void Amanhecer(int semente) { this.rng = new Random(semente); this.Hesitou = this.Lembrou = this.Tateou = this.AchouSozinho = this.ViuFechado = this.Experimentou = 0; this.Cruzou.Clear(); this.estranhouHoje.Clear(); }

    /// <summary>Caminhos que ele lembra: os que o jogador andou com ele atrás (aula) e, do Cobre em diante, os que ele achou.</summary>
    public List<Trilha> Trilhas { get; } = new();

    /// <summary>
    /// O jogador liga o Seguir e anda com ele até o canteiro: o caminho vira uma trilha lembrada, e as passagens dele
    /// entram na memória. Do Ferro em diante, o chão da trilha também entra no que ele lembra.
    /// </summary>
    public void Aula(Fazenda f, List<Point> caminho)
    {
        if (caminho.Count < 2) return;
        foreach (Point p in caminho) if (f.Passagem(p)) this.Passagens.Add(p);
        if (this.Tier.LembraCaminho) foreach (Point p in caminho) this.Lembrado[p] = f.Ler(p);
        this.Guardar(new Trilha { Pontos = caminho });
    }

    private void Guardar(Trilha t)
    {
        this.Trilhas.RemoveAll(x => x.Pontos[0] == t.Pontos[0] && x.Pontos[^1] == t.Pontos[^1] && x.Propria == t.Propria);
        this.Trilhas.Insert(0, t);
        if (this.Trilhas.Count > 6) this.Trilhas.RemoveAt(this.Trilhas.Count - 1);
    }

    /// <summary>Uma trilha que o leva de perto de onde está até mais perto do alvo (a mais nova primeiro).</summary>
    /// <summary>
    /// Uma trilha que o leva de perto de onde está até perto do alvo (a mais nova primeiro). "Perto" é andando, até 12
    /// casas: é o pedaço que ele conhece, por onde entrou e saiu da trilha. Se o alvo já está a 12 casas andando, não usa.
    /// </summary>
    private (Trilha T, int I, int J)? EscolherTrilha(Fazenda f, Point at, Point alvo)
    {
        if (Fazenda.Dist(at, alvo) <= 4) return null;
        var deAt = Andando(f, at, 12);
        if (deAt.ContainsKey(alvo)) return null;
        var doAlvo = Andando(f, alvo, 12);
        foreach (Trilha t in this.Trilhas)
        {
            if (t.Falhas >= 2) continue;
            var pts = t.Pontos;
            var perto = Enumerable.Range(0, pts.Count).Where(k => deAt.ContainsKey(pts[k])).ToList();
            var chega = Enumerable.Range(0, pts.Count).Where(k => doAlvo.ContainsKey(pts[k])).ToList();
            if (perto.Count == 0 || chega.Count == 0) continue;
            int i = perto.MinBy(k => deAt[pts[k]]);
            int j = chega.MinBy(k => doAlvo[pts[k]]);
            if (i == j) continue;
            return (t, i, j);
        }
        return null;
    }

    private static Dictionary<Point, int> Andando(Fazenda f, Point de, int max)
    {
        var d = new Dictionary<Point, int> { [de] = 0 };
        var fila = new Queue<Point>(); fila.Enqueue(de);
        while (fila.TryDequeue(out Point a))
        {
            if (d[a] >= max) continue;
            foreach (Point m in Dirs) { Point p = a + m; if (f.Passa(p) && d.TryAdd(p, d[a] + 1)) fila.Enqueue(p); }
        }
        return d;
    }

    /// <summary>Anda até <paramref name="alvo"/>. Devolve como terminou e quantos passos deu (cada um custa 1/velocidade).</summary>
    public (FimTrecho Fim, int Passos) Andar(Fazenda f, Point inicio, Point alvo, int custo, int tentativa, ref Point posicao)
    {
        Point at = inicio;
        int melhor = Fazenda.Dist(at, alvo), repetidos = 0, saldo = 3 * custo + 16, passos = 0;
        var vistos = new HashSet<Point>();
        var andados = new List<Point> { at };
        this.recentes.Clear(); this.anterior = -1; this.explorar = null;
        int tatear = 0, mao = 0, distTatear = 0;
        Point? experimentar = null; bool experimentouNeste = false;
        var estranhouNeste = new HashSet<Point>();
        bool tocando = false, tateouNeste = false;
        List<Point> plano = null;
        if (this.Tier.LembraCaminho) plano = this.Planejar(at, alvo);

        // um caminho que ele lembra (a aula, o que achou tateando ou, do Ferro em diante, por onde já passou) vem primeiro.
        // Cada tier faz tudo o que o anterior fazia: o Ferro em diante também tateia a cerca quando o plano não acha nada.
        (Trilha T, int I, int J)? trilha = this.EscolherTrilha(f, at, alvo);
        // o Irídio larga a trilha quando o que ele já conhece dá um caminho bem mais curto (atalho)
        if (trilha is var (tA, iA, jA) && this.Tier.Atalhos && this.Planejar(at, alvo, otimista: false) is { } curto
            && curto.Count + 4 < Math.Abs(jA - iA) + Fazenda.Dist(tA.Pontos[jA], alvo)) trilha = null;
        int idx = trilha?.I ?? 0, avancoTrilha = 0;
        // o orçamento conta o caminho que ele pretende fazer: se o jogador abriu um atalho, o menor caminho encolhe,
        // mas quem segue a trilha de sempre não pode ser dado como perdido por isso (achado do ensaio 3)
        if (trilha is var (tO, iO, jO)) saldo = 3 * Math.Max(custo, Math.Abs(jO - iO) + Fazenda.Dist(tO.Pontos[jO], alvo)) + 16;
        if (trilha != null) this.Lembrou++;
        void ComecarTatear()
        {
            tatear = 200; tocando = false; tateouNeste = true; this.Tateou++;
            mao = this.DirecaoPara(at, alvo); distTatear = Fazenda.Dist(at, alvo);
        }
        // já se perdeu neste caminho e não lembra de nenhum: do Cobre em diante, tateia a cerca
        if (trilha == null && this.PodeTatear && (tentativa >= 1 || this.Tier.LembraCaminho && plano == null)) ComecarTatear();

        (FimTrecho, int) Fim(FimTrecho fim)
        {
            // (a posição final é devolvida pelo chamador)
            if (trilha is var (tF, _, _))
            {
                if (fim == FimTrecho.Chegou) tF.Falhas = 0;
                else
                {
                    // falhou pela trilha: desconfia de toda trilha que passa pelas mesmas passagens
                    var portoes = tF.Pontos.Where(this.Passagens.Contains).ToHashSet();
                    foreach (Trilha o in this.Trilhas) if (o == tF || o.Pontos.Any(portoes.Contains)) o.Falhas++;
                }
            }
            // o Cobre guarda o caminho que achou tateando (sem as voltas)
            // (do Ferro em diante, também guarda todo caminho longo que deu certo: "lembra por onde passou")
            if (fim != FimTrecho.Chegou && experimentouNeste) foreach (Point p in estranhouNeste) this.estranhou[p] = 0;
            if (fim == FimTrecho.Chegou && (experimentouNeste || tateouNeste && this.Tier.AchaSozinho || this.Tier.LembraCaminho && passos > 20))
            {
                var limpo = new List<Point>();
                foreach (Point p in andados) { int k = limpo.IndexOf(p); if (k >= 0) limpo.RemoveRange(k + 1, limpo.Count - k - 1); else limpo.Add(p); }
                if (limpo.Count > 4) this.Guardar(new Trilha { Pontos = limpo, Propria = true });
            }
            return (fim, passos);
        }

        while (at != alvo)
        {
            int dist = Fazenda.Dist(at, alvo);
            bool nova = vistos.Add(at);
            if (dist < melhor) repetidos = 0; else if (!nova) repetidos++;
            melhor = Math.Min(dist, melhor);
            if (repetidos >= 16 || saldo-- <= 0) { Log?.Invoke($"PERDIDO em {at} de {inicio} para {alvo}, trilha={(trilha != null)} idx={idx} rep={repetidos} saldo={saldo}"); posicao = at; return Fim(FimTrecho.Perdido); }

            bool replanejar = this.Observar(f, at);
            if (this.Tier.LembraCaminho && (replanejar || this.Tier.Atalhos || plano == null || !plano.Contains(at) && plano.Count > 0))
                plano = this.Planejar(at, alvo);

            // "isso é estranho": andando pelo caminho de sempre, ele vê uma passagem aberta fora dele, para o lado de onde
            // vai. Cada dia em que vê conta uma vez; com dias suficientes (Tier.Limiar), na viagem seguinte ele experimenta.
            if (trilha is var (tE, _, _) && experimentar == null && !experimentouNeste)
            {
                int r = this.Tier.Visao;
                for (int y = -r; y <= r && experimentar == null; y++) for (int x = -r; x <= r; x++)
                {
                    Point p = new(at.X + x, at.Y + y);
                    if (!f.Passagem(p) || !f.Passa(p) || tE.Pontos.Contains(p) || Fazenda.Dist(p, alvo) + 2 >= dist) continue;
                    estranhouNeste.Add(p);
                    if (this.estranhouHoje.Add(p)) this.estranhou[p] = this.estranhou.GetValueOrDefault(p) + 1;
                    if (this.estranhou[p] >= this.Tier.Limiar) { experimentar = p; experimentouNeste = true; this.Experimentou++; trilha = null; break; }
                }
            }
            if (experimentar == at) experimentar = null;

            // hesitou: voltou ao mesmo tile três vezes
            if (this.recentes.Count(p => p == at) >= 3 && trilha == null && tatear == 0 && experimentar == null)
            {
                this.Hesitou++;
                Log?.Invoke($"hesitou em {at} indo de {inicio} para {alvo}; trilha={(trilha != null)} tatear={tatear} exp={experimentar}");
                trilha = this.EscolherTrilha(f, at, alvo);
                if (trilha != null) { idx = trilha.Value.I; avancoTrilha = 0; this.Lembrou++; }
                // pedir ajuda: o "só pede" pede na hora; o "tateia e pede" pede se já tateou neste caminho e continua perdido
                else if (this.Pede && (this.Socorro == Socorro.Pedir || tateouNeste)) { posicao = at; return Fim(FimTrecho.PediuAjuda); }
                else if (this.PodeTatear) ComecarTatear();
            }

            // a rede escolhe TODO passo; a trilha, o tatear e o plano só mudam para onde ela está mirando
            Point mira = alvo;
            if (experimentar is Point ex) mira = ex;
            else if (trilha is var (t, _, j))
            {
                var pts = t.Pontos;
                int sg = Math.Sign(j - idx);
                for (int k = idx; sg != 0 && k != j + sg; k += sg) if (Fazenda.Dist(at, pts[k]) <= 1) idx = k;
                // andar pela trilha é progresso, mesmo quando ela se afasta do alvo (o detector de preso conta isso)
                if (Math.Abs(idx - trilha.Value.I) > avancoTrilha) { avancoTrilha = Math.Abs(idx - trilha.Value.I); repetidos = 0; }
                if (idx == j) trilha = null;
                // longe da trilha: primeiro volta para ela; nela: mira duas casas adiante
                else if (Fazenda.Dist(at, pts[idx]) > 1) mira = pts[idx];
                else { int m = idx; for (int c = 0; c < 2 && m != j; c++) m += sg; mira = pts[m]; }
            }
            else if (tatear > 0)
            {
                tatear--;
                // larga a cerca quando está mais perto do que quando começou E a casa na direção do alvo está livre
                if (tocando && dist < distTatear - 1 && f.Passa(at + Dirs[this.DirecaoPara(at, alvo)])) tatear = 0;
                else if (!tocando)
                {
                    // anda reto na direção do alvo até encostar numa cerca
                    if (f.Passa(at + Dirs[mao])) mira = at + Dirs[mao];
                    else { tocando = true; while (!f.Passa(at + Dirs[mao])) mao = (mao + 3) % 4; mira = at + Dirs[mao]; }
                }
                else
                {
                    // tatear a cerca: a mira é a casa seguinte com a mão direita na parede
                    for (int k = 1; k >= -2; k--)
                    {
                        int d = ((mao + k) % 4 + 4) % 4;
                        Point c = at + Dirs[d];
                        if (f.Passa(c)) { mira = c; break; }
                    }
                }
            }
            else if (plano != null && plano.Count > 0) mira = this.PontoDoPlano(plano, at);

            Point prox = this.Passo(at, mira, f.Ler);
            if (tatear > 0 && tocando && prox != at) mao = this.DirecaoPara(at, prox);
            if (!f.Passa(prox) || Fazenda.Dist(at, prox) > 1) throw new Exception("Passo ilegal.");
            passos++;
            this.recentes.Enqueue(prox); if (this.recentes.Count > 20) this.recentes.Dequeue();
            at = prox;
            andados.Add(at);
            if (f.Passagem(at)) this.Cruzou.Add(at);
        }
        posicao = at;
        return Fim(FimTrecho.Chegou);
    }

    /// <summary>
    /// O que ele vê nesta casa. Do Cobre em diante, uma passagem vista entra na memória. Do Ferro em diante, ele lembra o
    /// chão; o Ferro continua acreditando num portão que ele conhece mesmo vendo-o fechado, o Ouro corrige.
    /// </summary>
    private bool Observar(Fazenda f, Point at)
    {
        bool mudou = false;
        int r = this.Tier.Visao;
        for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++)
        {
            Point p = new(at.X + x, at.Y + y);
            Tl t = f.Ler(p);
            if (f.Passagem(p) && this.Tier.AchaSozinho && this.Passagens.Add(p)) { this.AchouSozinho++; mudou = true; }
            if (this.Passagens.Contains(p) && !f.Passa(p))
            {
                this.ViuFechado++;
                // o Ouro percebe o portão fechado e deixa de confiar nas trilhas que passavam por ele
                if (this.Tier.AtualizaPortao) foreach (Trilha tr in this.Trilhas) if (tr.Pontos.Contains(p)) tr.Falhas = 2;
                if (this.Tier.AtualizaPortao) { this.Passagens.Remove(p); mudou = true; }
                else continue;   // o Ferro não acredita: o portão "continua aberto" na memória
            }
            if (this.Tier.LembraCaminho && (!this.Lembrado.TryGetValue(p, out Tl antes) || antes != t)) { this.Lembrado[p] = t; mudou |= t == Tl.Block; }
        }
        return mudou;
    }

    private Point? PassagemNaVista(Fazenda f, Point at)
    {
        int r = this.Tier.Visao;
        for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++)
        {
            Point p = new(at.X + x, at.Y + y);
            if (f.Passagem(p) && f.Passa(p)) { if (this.Passagens.Add(p)) this.AchouSozinho++; return p; }
        }
        return null;
    }

    /// <summary>
    /// Planeja pelo que lembra (Ferro em diante). Ferro e Ouro só passam por onde já viram; o Irídio arrisca o que
    /// ainda não viu (acha atalhos). Passagens conhecidas contam como abertas.
    /// </summary>
    private List<Point> Planejar(Point de, Point para, bool? otimista = null)
    {
        bool Pode(Point p)
        {
            if (this.Passagens.Contains(p)) return true;
            if (this.Lembrado.TryGetValue(p, out Tl t)) return t != Tl.Block && t != Tl.Water;
            return (otimista ?? this.Tier.Atalhos) || Fazenda.Dist(p, para) <= 1 || Fazenda.Dist(p, de) <= this.Tier.Visao;
        }
        var pai = new Dictionary<Point, Point> { [de] = de };
        var fila = new Queue<Point>(); fila.Enqueue(de);
        while (fila.TryDequeue(out Point a) && pai.Count < 6000)
        {
            if (a == para)
            {
                var r = new List<Point>();
                for (Point c = a; c != de; c = pai[c]) r.Add(c);
                r.Reverse();
                return r;
            }
            foreach (Point d in Dirs)
            {
                Point p = a + d;
                if (Math.Abs(p.X - de.X) > 30 || Math.Abs(p.Y - de.Y) > 30 || pai.ContainsKey(p) || !Pode(p)) continue;
                pai[p] = a; fila.Enqueue(p);
            }
        }
        return null;
    }

    /// <summary>O ponto do plano que a rede mira: o mais adiante dentro da visão.</summary>
    private Point PontoDoPlano(List<Point> plano, Point at)
    {
        int i = plano.IndexOf(at);
        Point mira = plano[^1];
        for (int k = i + 1; k < plano.Count; k++)
        {
            if (Math.Max(Math.Abs(plano[k].X - at.X), Math.Abs(plano[k].Y - at.Y)) > this.Tier.Visao) break;
            mira = plano[k];
            if (k == plano.Count - 1) break;
        }
        if (i + 1 < plano.Count && Math.Max(Math.Abs(mira.X - at.X), Math.Abs(mira.Y - at.Y)) > this.Tier.Visao) mira = plano[i + 1];
        return mira;
    }

    private int DirecaoPara(Point de, Point para)
    {
        int dx = para.X - de.X, dy = para.Y - de.Y;
        return Math.Abs(dx) >= Math.Abs(dy) ? (dx > 0 ? 1 : 3) : (dy > 0 ? 2 : 0);
    }

    /// <summary>
    /// Um passo da rede, como o StepPolicy do mod (exploração pela borda da visão quando o alvo não está à vista),
    /// com o raio de visão do tier.
    /// </summary>
    private Point Passo(Point at, Point goal, Func<Point, Tl> ler)
    {
        int vis = this.Tier.Visao;
        var map = new Map();
        for (int y = Centro.Y - vis; y <= Centro.Y + vis; y++)
            for (int x = Centro.X - vis; x <= Centro.X + vis; x++)
                if (map.In(x, y)) map.T[x, y] = ler(new Point(at.X + x - Centro.X, at.Y + y - Centro.Y));
        var walker = new Walker { Pos = Centro, PrevMove = this.anterior };
        foreach (Point p in this.recentes) walker.Push(new P(Centro.X + p.X - at.X, Centro.Y + p.Y - at.Y));
        P Local(Point p) => new(Centro.X + p.X - at.X, Centro.Y + p.Y - at.Y);
        Point Mundo(P p) => new(at.X + p.X - Centro.X, at.Y + p.Y - Centro.Y);
        bool NaVista(P p) => Math.Abs(p.X - Centro.X) <= vis && Math.Abs(p.Y - Centro.Y) <= vis && map.In(p.X, p.Y);

        var visivel = new HashSet<P> { Centro };
        var fronteira = new Queue<P>(); fronteira.Enqueue(Centro);
        while (fronteira.TryDequeue(out P q))
            foreach (P m in Nav.Moves)
            {
                P n = new(q.X + m.X, q.Y + m.Y);
                if (NaVista(n) && map.Pass(n) && visivel.Add(n)) fronteira.Enqueue(n);
            }
        int stop = 0;
        P alvo = Local(goal);
        if (!visivel.Any(p => Dist(p, alvo) <= stop))
        {
            if (this.explorar is not Point e || e == at || !visivel.Contains(Local(e)))
                this.explorar = visivel.Where(p => p != Centro && Nav.Moves.Any(d => !NaVista(new P(p.X + d.X, p.Y + d.Y))))
                    .OrderBy(p => Dist(p, alvo) + 5 * walker.Recent.Count(v => v == p)).ThenBy(p => p.Y).ThenBy(p => p.X)
                    .Select(p => (Point?)Mundo(p)).FirstOrDefault();
            if (this.explorar is Point ex) alvo = Local(ex);
        }
        else this.explorar = null;
        // a rede de fábrica foi treinada com visão 2: um alvo mais longe vira o ponto a até 2 casas no caminho que ele vê
        if (Math.Max(Math.Abs(alvo.X - Centro.X), Math.Abs(alvo.Y - Centro.Y)) > 2)
        {
            var pai = new Dictionary<P, P> { [Centro] = Centro };
            var fila = new Queue<P>(); fila.Enqueue(Centro);
            P chegou = Centro; int melhor = int.MaxValue;
            while (fila.TryDequeue(out P q))
            {
                int d = Dist(q, alvo);
                if (d < melhor) { melhor = d; chegou = q; }
                if (d == 0) break;
                foreach (P m in Nav.Moves)
                {
                    P n = new(q.X + m.X, q.Y + m.Y);
                    if (visivel.Contains(n) && !pai.ContainsKey(n)) { pai[n] = q; fila.Enqueue(n); }
                }
            }
            P c = chegou;
            while (Math.Max(Math.Abs(c.X - Centro.X), Math.Abs(c.Y - Centro.Y)) > 2) c = pai[c];
            if (c != Centro) alvo = c;
        }
        var (moves, features) = Senses.Build(map, walker, alvo, 2, stop, -1, useStopRange: true);
        float[] probs = this.rede.Probs(features, Run.PlayTemp);
        double sorteio = this.rng.NextDouble();
        int k = 0;
        while (k < probs.Length - 1 && (sorteio -= probs[k]) >= 0) k++;
        int dir = moves[k];
        if (dir < Nav.Moves.Length) { this.anterior = dir; at += new Point(Nav.Moves[dir].X, Nav.Moves[dir].Y); }
        return at;
    }

    private static int Dist(P a, P b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
