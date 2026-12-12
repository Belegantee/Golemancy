// PROTOTYPE - NOT FOR PRODUCTION
using System.Globalization;
using System.Text;
using Microsoft.Xna.Framework;

namespace Progressao;

/// <summary>Resultado de um dia de rega.</summary>
internal sealed record Dia(int Regados, bool Terminou, double Tempo, int Falhas, bool Chamou, int Hesitou, int Lembrou, int Tateou, int AchouSozinho, int ViuFechado,
    int Pedidos = 0, double Ajudando = 0);

internal static class Simulacao
{
    private const double DuracaoDoDia = 1100;   // unidades de tempo: 1 passo do Pedra = 1
    private const int Giros = 4, Sementes = 10;
    // pedir ajuda: o jogador demora de 0 a 2 h de jogo para atender (o dia de 1100 tem cerca de 20 h: 55 por hora)
    private const double AtrasoMaximo = 110, IrAteOGolem = 15;

    /// <summary>
    /// Um dia: o canteiro amanhece seco, o golem sai da casa sem água e rega até acabar o canteiro ou o dia. Se ele se
    /// perde três vezes seguidas, senta e chama (balão "chamando") e o dia acaba para ele.
    /// </summary>
    public static Dia Regar(Golem g, Fazenda f, int semente)
    {
        g.Amanhecer(semente);
        Tier tier = g.Tier;
        var seco = new HashSet<Point>(f.Canteiro);
        int agua = 0, falhas = 0, seguidas = 0;
        Point at = f.Inicio;
        double t = 0;
        bool chamou = false;
        int pedidos = 0;
        double ajudando = 0;
        var atraso = new Random(semente * 7 + 3);
        while (t < DuracaoDoDia && seco.Count > 0)
        {
            Point tarefa = agua == 0 ? f.Agua : seco.OrderBy(p => Fazenda.Dist(at, p)).ThenBy(p => p.Y).ThenBy(p => p.X).First();
            var acesso = f.Acesso(at, tarefa);
            if (acesso == null) break;
            var (fim, passos) = g.Andar(f, at, acesso.Value.Alvo, acesso.Value.Custo, seguidas, ref at);
            t += passos / tier.Velocidade;
            if (fim != FimTrecho.Chegou && g.Pede)
            {
                // ele para e pede ajuda; o jogador vem (0 a 2 h depois), fala com ele, escolhe "me siga" e anda na frente
                // de onde ele está até o lugar; o caminho vira uma aula
                pedidos++;
                t += atraso.NextDouble() * AtrasoMaximo;
                var caminho = f.Caminho(at, acesso.Value.Alvo);
                if (caminho.Count > 0 && caminho[^1] != acesso.Value.Alvo) caminho.Add(acesso.Value.Alvo);
                if (caminho.Count >= 2)
                {
                    var (chegou, seguiu) = g.Seguir(f, caminho, ref at);
                    t += seguiu / tier.Velocidade;
                    ajudando += IrAteOGolem + seguiu / tier.Velocidade;
                    if (chegou) { g.Aula(f, caminho); fim = FimTrecho.Chegou; }
                }
                else if (at == acesso.Value.Alvo) fim = FimTrecho.Chegou;
            }
            if (fim != FimTrecho.Chegou)
            {
                falhas++; t += 30;   // "me perdi": espera um pouco antes de tentar de novo
                if (++seguidas >= 3) { chamou = true; break; }
                continue;
            }
            seguidas = 0;
            t += 4 / tier.Velocidade;
            if (agua == 0) { agua = tier.Agua; continue; }
            // um golpe de rega com a área do tier, à frente dele
            Point d = new(Math.Sign(tarefa.X - at.X), Math.Sign(tarefa.Y - at.Y));
            Point lado = new(-d.Y, d.X);
            int meia = tier.Largura / 2;
            for (int l = 0; l < tier.Comprimento && agua > 0; l++)
                for (int w = -meia; w <= meia && agua > 0; w++)
                {
                    Point p = new(tarefa.X + d.X * l + lado.X * w, tarefa.Y + d.Y * l + lado.Y * w);
                    if (seco.Remove(p)) agua--;
                }
        }
        return new Dia(f.Canteiro.Count - seco.Count, seco.Count == 0, Math.Min(t, DuracaoDoDia), falhas, chamou,
            g.Hesitou, g.Lembrou, g.Tateou, g.AchouSozinho, g.ViuFechado, pedidos, ajudando);
    }

    private static void Aula(Golem g, Fazenda f) => g.Aula(f, f.Caminho(f.Inicio, f.Canteiro[0]));

    // ------------------------------------------------------------------ ensaio 1: cada tier nas mesmas condições
    private static void MesmasCondicoes(StringBuilder txt, StreamWriter csv)
    {
        const int Dias = 8;
        txt.AppendLine("## Ensaio 1: cada tier, novo, na mesma fazenda (8 dias, 40 fazendas por linha)");
        txt.AppendLine();
        txt.AppendLine("Regados: média de tiles regados no dia, de 40. Completo: fazendas em que regou tudo. Chamou: fazendas em que sentou e chamou.");
        txt.AppendLine();
        foreach (string caso in new[] { "livre", "L4", "L10", "L16", "troca10", "duploU", "duploU+" })
        foreach (bool ajuda in new[] { false, true })
        {
            txt.AppendLine($"### {caso}, {(ajuda ? "com aula (o jogador mostra o portão quando ele chama)" : "sem ajuda")}");
            txt.AppendLine();
            txt.AppendLine("| Tier | Dia 1 regados | Dia 2 | Dia 3 | Dia 5 | Dia 8 | Dias completos (de 8) | Chamou no dia 1 | Chamou nos dias 2-8 | Tempo médio quando completa |");
            txt.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
            foreach (Tier tier in Tier.Todos)
            {
                var dias = new List<Dia>[Dias + 1];
                for (int i = 1; i <= Dias; i++) dias[i] = new();
                for (int giro = 0; giro < Giros; giro++)
                for (int s = 0; s < Sementes; s++)
                {
                    var g = new Golem(tier);
                    for (int dia = 1; dia <= Dias; dia++)
                    {
                        var f = new Fazenda(caso, giro, dia, diaTroca: 5);
                        var r = Regar(g, f, 1000 * s + dia);
                        dias[dia].Add(r);
                        csv.WriteLine($"1,{caso},{(ajuda ? 1 : 0)},{tier.Nome},{giro},{s},{dia},{r.Regados},{(r.Terminou ? 1 : 0)},{r.Tempo:F0},{r.Falhas},{(r.Chamou ? 1 : 0)},{r.Hesitou},{r.Lembrou},{r.Tateou},{r.AchouSozinho},{r.ViuFechado}");
                        if (r.Chamou && ajuda) Aula(g, new Fazenda(caso, giro, dia + 1, diaTroca: 5));
                    }
                }
                double Med(int d) => dias[d].Average(x => x.Regados);
                double completos = Enumerable.Range(1, Dias).Average(d => dias[d].Count(x => x.Terminou)) * Dias / (Giros * Sementes);
                var tempos = Enumerable.Range(1, Dias).SelectMany(d => dias[d]).Where(x => x.Terminou).Select(x => x.Tempo).ToList();
                string tempo = tempos.Count == 0 ? "-" : tempos.Average().ToString("F0");
                int chamou1 = dias[1].Count(x => x.Chamou);
                int chamouDepois = Enumerable.Range(2, Dias - 1).Sum(d => dias[d].Count(x => x.Chamou));
                txt.AppendLine($"| {tier.Nome} | {Med(1):F1} | {Med(2):F1} | {Med(3):F1} | {Med(5):F1} | {Med(8):F1} | {completos:F1} | {chamou1}/40 | {chamouDepois}/280 | {tempo} |");
            }
            txt.AppendLine();
        }
    }

    // ------------------------------------------------------------------ ensaio 2: o mesmo golem evoluindo
    private sealed record Fase(int Tier, string Caso, int Dias, int DiaTroca, string Descricao);

    private static void Evolucao(StringBuilder txt, StreamWriter csv)
    {
        var fases = new[]
        {
            new Fase(0, "L10", 30, 99, "Pedra, 30 dias numa cerca em L com o portão a 10 casas"),
            new Fase(1, "troca10", 15, 6, "Cobre, 15 dias; no 6º dia o jogador fecha o portão e abre outro"),
            new Fase(2, "L16", 15, 99, "Ferro, 15 dias; o jogador aumentou a cerca (portão a 16 casas)"),
            new Fase(3, "troca16", 15, 6, "Ouro, 15 dias; no 6º dia o portão de 16 casas muda de lugar"),
            new Fase(4, "atalho16", 15, 6, "Irídio, 15 dias; no 6º dia o jogador abre um buraco na cerca bem em frente ao canteiro"),
        };
        txt.AppendLine("## Ensaio 2: o mesmo golem, de Pedra a Irídio (com aula quando chama)");
        txt.AppendLine();
        txt.AppendLine("Em cada fase, três golens vivem os mesmos dias na mesma fazenda: **evoluído** (o golem que veio da fase anterior, subiu de tier e manteve a memória), **novo** (um golem recém-construído do mesmo tier) e **sem evoluir** (o golem da fase anterior, que ficou no tier antigo, com a mesma memória).");
        txt.AppendLine();
        txt.AppendLine("| Fase | Golem | Regados por dia (de 40) | Dias completos | Chamou (dias) | Tempo médio quando completa | Dias 1-5 da fase | Dias 6-15 da fase |");
        txt.AppendLine("|---|---|---:|---:|---:|---:|---:|---:|");
        var evoluidos = new List<Golem>();
        for (int giro = 0; giro < Giros; giro++) for (int s = 0; s < Sementes; s++) evoluidos.Add(new Golem(Tier.Todos[0]));
        int diaGlobal = 0;
        foreach (var (fase, fi) in fases.Select((f, i) => (f, i)))
        {
            var grupos = new Dictionary<string, List<(int Dia, Dia R)>> { ["evoluído"] = new(), ["novo"] = new(), ["sem evoluir"] = new() };
            var proximos = new List<Golem>();
            for (int k = 0; k < evoluidos.Count; k++)
            {
                int giro = k / Sementes, s = k % Sementes;
                Golem evo = evoluidos[k];
                Golem parado = fi == 0 ? null : Clonar(evo, Tier.Todos[fase.Tier - 1]);
                evo.Tier = Tier.Todos[fase.Tier];
                Golem novo = fi == 0 ? null : new Golem(Tier.Todos[fase.Tier]);
                foreach (var (nome, g) in new[] { ("evoluído", evo), ("novo", novo), ("sem evoluir", parado) })
                {
                    if (g == null) continue;
                    for (int dia = 1; dia <= fase.Dias; dia++)
                    {
                        var f = new Fazenda(fase.Caso, giro, dia, fase.DiaTroca);
                        var r = Regar(g, f, 1000 * s + diaGlobal + dia);
                        grupos[nome].Add((dia, r));
                        csv.WriteLine($"2,{fase.Caso},1,{nome}:{g.Tier.Nome},{giro},{s},{diaGlobal + dia},{r.Regados},{(r.Terminou ? 1 : 0)},{r.Tempo:F0},{r.Falhas},{(r.Chamou ? 1 : 0)},{r.Hesitou},{r.Lembrou},{r.Tateou},{r.AchouSozinho},{r.ViuFechado}");
                        if (r.Chamou) Aula(g, new Fazenda(fase.Caso, giro, dia + 1, fase.DiaTroca));
                    }
                }
                proximos.Add(evo);
            }
            evoluidos = proximos;
            foreach (var (nome, lista) in grupos)
            {
                if (lista.Count == 0) continue;
                string tierNome = nome == "sem evoluir" ? Tier.Todos[fase.Tier - 1].Nome : Tier.Todos[fase.Tier].Nome;
                var ok = lista.Where(x => x.R.Terminou).Select(x => x.R.Tempo).ToList();
                double comp = lista.Count(x => x.R.Terminou) / (double)evoluidos.Count;
                double cham = lista.Count(x => x.R.Chamou) / (double)evoluidos.Count;
                double ini = lista.Where(x => x.Dia <= 5).Average(x => x.R.Regados);
                double fim = lista.Where(x => x.Dia > 5).DefaultIfEmpty((0, null)).Where(x => x.R != null).Select(x => (double)x.R.Regados).DefaultIfEmpty(double.NaN).Average();
                txt.AppendLine($"| {fi + 1}. {fase.Descricao} | {nome} ({tierNome}) | {lista.Average(x => x.R.Regados):F1} | {comp:F1} de {fase.Dias} | {cham:F1} | {(ok.Count == 0 ? "-" : ok.Average().ToString("F0"))} | {ini:F1} | {(double.IsNaN(fim) ? "-" : fim.ToString("F1"))} |");
            }
            diaGlobal += fase.Dias;
        }
        txt.AppendLine();
    }


    // ------------------------------------------------------------------ ensaio 3: o jogador melhora o caminho
    /// <summary>
    /// Duplo U por 20 dias. Nos dias 1-5 só existe o caminho longo (com aula quando chama). No dia 6 o jogador põe dois
    /// portões novos, um de frente para o outro. Ninguém é avisado: o golem precisa ver o portão e estranhar.
    /// </summary>
    private static void PortaoNovo(StringBuilder txt, StreamWriter csv)
    {
        const int Dias = 20, Troca = 6;
        txt.AppendLine("## Ensaio 3: o jogador abre um caminho melhor (duplo U, portões novos no dia 6)");
        txt.AppendLine();
        txt.AppendLine("Ninguém avisa o golem. Ele só muda de caminho depois de ver o portão novo aberto em alguns dias diferentes (Pedra 6, Cobre 4, Ferro 3, Ouro 2, Irídio 1) e experimentar. Quando ele chama, a aula mostra o caminho de sempre. \"Mostrou\": o jogador liga o Seguir e anda com ele pelo caminho novo no dia 8.");
        txt.AppendLine();
        txt.AppendLine("| Golem | Já usava o novo no dia 6 | Até o dia 7 | Até o dia 10 | Até o dia 20 | Dia mediano em que achou | Achou estranhando (não por acaso) | Tempo por dia, dias 2-5 | Dias 6-8 | Dias 16-20 |");
        txt.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
        var linhas = Tier.Todos.Select(t => (t, false)).Append((Tier.Todos[0], true));
        foreach (var (tier, mostrou) in linhas)
        {
            var achou = new List<int>();
            int proposital = 0;
            var tempos = new Dictionary<int, List<double>>();
            for (int giro = 0; giro < Giros; giro++)
            {
                var novos = new Fazenda("duploUportao", giro, Troca, Troca).Passagens.Except(new Fazenda("duploUportao", giro, 1, Troca).Passagens).ToHashSet();
                for (int s = 0; s < Sementes; s++)
                {
                    var g = new Golem(tier);
                    int primeiro = 99;
                    for (int dia = 1; dia <= Dias; dia++)
                    {
                        var f = new Fazenda("duploUportao", giro, dia, Troca);
                        if (mostrou && dia == 8) g.Aula(f, f.Caminho(f.Inicio, f.Canteiro[0]));
                        var r = Regar(g, f, 1000 * s + dia);
                        (tempos.TryGetValue(dia, out var l) ? l : tempos[dia] = new()).Add(r.Tempo);
                        if (primeiro == 99 && g.Cruzou.Overlaps(novos)) { primeiro = dia; if (g.Experimentou > 0) proposital++; }
                        csv.WriteLine($"3,duploUportao,{(mostrou ? 1 : 0)},{tier.Nome},{giro},{s},{dia},{r.Regados},{(r.Terminou ? 1 : 0)},{r.Tempo:F0},{r.Falhas},{(r.Chamou ? 1 : 0)},{r.Hesitou},{r.Lembrou},{r.Tateou},{r.AchouSozinho},{r.ViuFechado}");
                        // a aula de quando ele chama mostra o caminho de sempre: aqui medimos se ele percebe sozinho
                        if (r.Chamou) Aula(g, new Fazenda("duploUportao", giro, 1, Troca));
                    }
                    achou.Add(primeiro);
                }
            }
            int n = achou.Count;
            string Ate(int d) => $"{achou.Count(x => x <= d) * 100 / n}%";
            var ordem = achou.OrderBy(x => x).ToList();
            string mediano = ordem[n / 2] == 99 ? "não achou" : $"dia {ordem[n / 2]}";
            double T(int a, int b) => Enumerable.Range(a, b - a + 1).SelectMany(d => tempos[d]).Average();
            txt.AppendLine($"| {tier.Nome}{(mostrou ? ", e o jogador mostrou no dia 8" : "")} | {Ate(6)} | {Ate(7)} | {Ate(10)} | {Ate(20)} | {mediano} | {proposital}/{achou.Count(x => x < 99)} | {T(2, 5):F0} | {T(6, 8):F0} | {T(16, 20):F0} |");
        }
        txt.AppendLine();
        txt.AppendLine("Tempo por dia: quanto do dia (de 1100) ele gastou; menos é melhor.");
        txt.AppendLine();
    }

    // ------------------------------------------------------------------ ensaio 4: pedir ajuda em vez de se virar
    /// <summary>
    /// Pedra (e Cobre, para comparar) por 20 dias, nas mesmas fazendas e sementes, com quatro jeitos de reagir quando se
    /// perde: como é hoje (Pedra senta e chama depois de três perdas; aula no dia seguinte), tateia a cerca, pede ajuda
    /// na hora, ou tateia e pede se o tatear falhar. Toda aula e toda ajuda mostram o menor caminho da fazenda daquele dia.
    /// </summary>
    private static void PedirAjuda(StringBuilder txt, StreamWriter csv)
    {
        const int Dias = 20;
        txt.AppendLine("## Ensaio 4: pedir ajuda (Pedra e Cobre, 20 dias, 40 fazendas por linha)");
        txt.AppendLine();
        txt.AppendLine("Jeitos: **atual** (Pedra: perde três vezes, senta e chama, o jogador dá a aula no dia seguinte; Cobre: tateia a cerca e chama se não der), **tatear** (o Pedra também tateia), **pedir** (para e pede ajuda na hora; o jogador vem 0 a 2 h depois e anda na frente com ele seguindo), **tatear+pedir** (tateia primeiro e pede se não achar).");
        txt.AppendLine();
        txt.AppendLine("Pedidos: pedidos de ajuda por dia (média). Jogador: tempo total que o jogador gastou ajudando em 20 dias (aulas e atendimentos; 55 = 1 h de jogo). Portão novo: dia mediano em que passou a usar o portão novo (só na fazenda do portão novo).");
        txt.AppendLine();
        txt.AppendLine("| Fazenda | Golem | Jeito | Regados dia 1 | Dia 2 | Dia 5 | Dias 11-20 | Dias completos (de 20) | Pedidos dia 1 | Dias 2-5 | Dias 6-10 | Dias 11-20 | Chamou (dias) | Jogador (20 dias) | Portão novo |");
        txt.AppendLine("|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
        foreach (string caso in new[] { "L4", "L10", "L16", "duploU", "duploU+", "duploUportao" })
        foreach (Tier tier in Tier.Todos.Take(2))
        foreach (Socorro jeito in Enum.GetValues<Socorro>())
        {
            if (tier.AchaSozinho && jeito == Socorro.Tatear) continue;   // o Cobre já tateia: "tatear" é o atual dele
            int troca = caso == "duploUportao" ? 6 : 99;
            var dias = new List<Dia>[Dias + 1];
            for (int i = 1; i <= Dias; i++) dias[i] = new();
            var achou = new List<int>();
            double jogador = 0;
            for (int giro = 0; giro < Giros; giro++)
            {
                var novos = new Fazenda(caso, giro, 20, troca).Passagens.Except(new Fazenda(caso, giro, 1, troca).Passagens).ToHashSet();
                for (int s = 0; s < Sementes; s++)
                {
                    var g = new Golem(tier) { Socorro = jeito };
                    int primeiro = 99;
                    for (int dia = 1; dia <= Dias; dia++)
                    {
                        var f = new Fazenda(caso, giro, dia, troca);
                        var r = Regar(g, f, 1000 * s + dia);
                        dias[dia].Add(r);
                        jogador += r.Ajudando;
                        if (primeiro == 99 && novos.Count > 0 && g.Cruzou.Overlaps(novos)) primeiro = dia;
                        csv.WriteLine($"4,{caso},{jeito},{tier.Nome},{giro},{s},{dia},{r.Regados},{(r.Terminou ? 1 : 0)},{r.Tempo:F0},{r.Falhas},{(r.Chamou ? 1 : 0)},{r.Hesitou},{r.Lembrou},{r.Tateou},{r.AchouSozinho},{r.ViuFechado},{r.Pedidos},{r.Ajudando:F0}");
                        if (r.Chamou)
                        {
                            // a aula do dia seguinte: o jogador anda com ele da casa até o canteiro
                            var amanha = new Fazenda(caso, giro, dia + 1, troca);
                            var cam = amanha.Caminho(amanha.Inicio, amanha.Canteiro[0]);
                            g.Aula(amanha, cam);
                            jogador += IrAteOGolem + cam.Count;
                        }
                    }
                    achou.Add(primeiro);
                }
            }
            int n = Giros * Sementes;
            double R(int a, int b) => Enumerable.Range(a, b - a + 1).SelectMany(d => dias[d]).Average(x => x.Regados);
            double P(int a, int b) => Enumerable.Range(a, b - a + 1).SelectMany(d => dias[d]).Average(x => x.Pedidos);
            double completos = Enumerable.Range(1, Dias).Sum(d => dias[d].Count(x => x.Terminou)) / (double)n;
            double chamou = Enumerable.Range(1, Dias).Sum(d => dias[d].Count(x => x.Chamou)) / (double)n;
            var ordem = achou.OrderBy(x => x).ToList();
            string portao = caso != "duploUportao" ? "-" : ordem[n / 2] == 99 ? "não achou" : $"dia {ordem[n / 2]}";
            string nome = jeito switch { Socorro.Atual => "atual", Socorro.Tatear => "tatear", Socorro.Pedir => "pedir", _ => "tatear+pedir" };
            txt.AppendLine($"| {caso} | {tier.Nome} | {nome} | {R(1, 1):F1} | {R(2, 2):F1} | {R(5, 5):F1} | {R(11, 20):F1} | {completos:F1} | {P(1, 1):F2} | {P(2, 5):F2} | {P(6, 10):F2} | {P(11, 20):F2} | {chamou:F1} | {jogador / n:F0} | {portao} |");
        }
        txt.AppendLine();
    }

    private static Golem Clonar(Golem origem, Tier tier)
    {
        var g = new Golem(tier);
        foreach (Point p in origem.Passagens) g.Passagens.Add(p);
        foreach (var kv in origem.Lembrado) g.Lembrado[kv.Key] = kv.Value;
        foreach (var t in origem.Trilhas) g.Trilhas.Add(new Trilha { Pontos = t.Pontos, Falhas = t.Falhas, Propria = t.Propria });
        return g;
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var txt = new StringBuilder();
        using var csv = File.CreateText(args.Length > 0 ? args[0] : "dias.csv");
        csv.WriteLine("ensaio,fazenda,aula,golem,giro,semente,dia,regados,completo,tempo,falhas,chamou,hesitou,lembrou,tateou,achou_sozinho,viu_fechado,pedidos,ajudando");
        string so = args.Length > 2 ? args[2] : "123";
        if (so.Contains('1')) MesmasCondicoes(txt, csv);
        if (so.Contains('2')) Evolucao(txt, csv);
        if (so.Contains('3')) PortaoNovo(txt, csv);
        if (so.Contains('4')) PedirAjuda(txt, csv);
        if (so.Contains('5')) { csv.WriteLine("ensaio,fazenda,professor,golem,giro,semente,dia,jeito,passos,passos_troca,trocas,idas_agua,idas_bau,falhas"); Agenda.Ensaio(txt, csv); }
        if (so == "dbg")
        {
            var g = new Golem(Tier.Todos[0]);
            for (int dia = 1; dia <= 7; dia++)
            {
                var f = new Fazenda("duploUportao", 0, dia, 6);
                Golem.Log = dia == 2 ? s => Console.WriteLine($"dia {dia}: {s}") : null;
                var r = Regar(g, f, dia);
                Console.WriteLine($"dia {dia}: regados {r.Regados} falhas {r.Falhas} hesitou {r.Hesitou}");
                if (r.Chamou) Aula(g, new Fazenda("duploUportao", 0, 1, 6));
                if (dia == 1) Console.WriteLine(string.Join(" ", g.Trilhas[0].Pontos.Select((p, i) => $"{i}:{p.X},{p.Y}")));
            }
        }
        File.WriteAllText(args.Length > 1 ? args[1] : "resultados.md", txt.ToString());
        Console.Write(txt.ToString());
    }
}
