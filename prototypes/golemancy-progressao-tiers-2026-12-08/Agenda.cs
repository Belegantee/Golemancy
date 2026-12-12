// PROTOTYPE - NOT FOR PRODUCTION
using System.Text;
using Microsoft.Xna.Framework;

namespace Progressao;

/// <summary>
/// Ensaio 5, "o Cobre organiza o serviço" (quick spec golem-activities-and-tiers, 2026-12-08): o golem copia a agenda do
/// professor, mede o próprio dia, estranha quando as trocas de atividade custam caminhada, experimenta um jeito por dia
/// e fica com o mais barato. A rede continua escolhendo cada passo (<see cref="Golem.Andar"/>); só a agenda muda.
/// </summary>
internal static class Agenda
{
    private enum Atv { Colher, Regar }

    private sealed record Bloco(Atv A, int Lav, int Limite);   // Lav -1 = todas; Limite 0 = até acabar

    private sealed class Medida { public int Passos, PassosTroca, Trocas, Agua, Bau, Falhas, Tarefas; }

    private const int Dias = 12, Bolsa = 12, TrocaCara = 10;
    private const double Margem = 0.05;
    private const int DiasDeTeste = 2;    // dias de teste de cada jeito (com 1 o dia sorteado enganava)   // só troca de jeito se o novo for pelo menos 5% mais barato
    private static readonly string[] NomeJeito = { "o seu", "por atividade", "por lavoura" };

    private static List<Bloco> Professor(string tipo, Fazenda f)
    {
        var p = new List<Bloco>();
        if (tipo == "bagunceiro")   // pega água, rega 3, colhe 2 na outra lavoura, rega 3...
            for (int k = 0; k < 200; k++) { p.Add(new(Atv.Regar, k % 2, 3)); p.Add(new(Atv.Colher, (k + 1) % 2, 2)); }
        else if (tipo == "atividade") p.AddRange(PorAtividade(Atv.Colher));
        else p.AddRange(PorLavoura(Atv.Colher, f));
        return p;
    }

    private static IEnumerable<Bloco> PorAtividade(Atv primeira) => new[] { new Bloco(primeira, -1, 0), new Bloco(Outra(primeira), -1, 0) };

    private static IEnumerable<Bloco> PorLavoura(Atv primeira, Fazenda f)
    {
        // a lavoura mais perto da casa primeiro
        foreach (int l in Enumerable.Range(0, f.Lavouras.Count).OrderBy(l => f.Lavouras[l].Min(p => Fazenda.Dist(p, f.Inicio))))
        { yield return new(primeira, l, 0); yield return new(Outra(primeira), l, 0); }
    }

    private static Atv Outra(Atv a) => a == Atv.Colher ? Atv.Regar : Atv.Colher;

    /// <summary>Os três jeitos, na ordem de <see cref="NomeJeito"/>. A ordem dentro do bloco vem do professor.</summary>
    private static List<Bloco>[] Jeitos(string professor, Fazenda f)
    {
        var seu = Professor(professor, f);
        Atv primeira = seu[0].A;
        return new[] { seu, PorAtividade(primeira).ToList(), PorLavoura(primeira, f).ToList() };
    }

    /// <summary>Qual jeito é igual ao do professor (para não experimentar o mesmo duas vezes).</summary>
    private static int IgualAoSeu(string professor) => professor switch { "atividade" => 1, "lavoura" => 2, _ => -1 };

    /// <summary>Um dia de serviço com a agenda <paramref name="plano"/>. O balde mora na casa; largado no chão para colher.</summary>
    private static Medida Executar(Golem g, Fazenda f, List<Bloco> plano, int semente)
    {
        g.Amanhecer(semente);
        var sorteio = new Random(semente);
        var maduros = f.Canteiro.Where(_ => sorteio.NextDouble() < 0.5).ToHashSet();
        var secos = f.Canteiro.ToHashSet();
        var lav = new Dictionary<Point, int>();
        for (int l = 0; l < f.Lavouras.Count; l++) foreach (Point p in f.Lavouras[l]) lav[p] = l;
        var m = new Medida { Tarefas = maduros.Count + secos.Count };
        Tier tier = g.Tier;
        Point at = f.Inicio;
        Point? balde = f.Inicio;   // null = nas mãos
        int agua = 0, bolsa = 0;
        Atv? ultima = null;
        bool medindoTroca = false;
        int ultimaLav = -1;
        var largadas = new HashSet<int>();   // lavouras que ele já deixou para trás hoje
        void IrNaLavoura(Point t)
        {
            int l = lav[t];
            if (ultimaLav >= 0 && l != ultimaLav) { largadas.Add(ultimaLav); if (largadas.Contains(l)) medindoTroca = true; }   // voltou para uma lavoura que já tinha largado
            Ir(t);
            medindoTroca = false;
            ultimaLav = l;
        }

        // passos_troca = só o que andou para buscar o balde que tinha largado no chão (o desperdício de trocar de atividade)
        void Contar(int passos) { m.Passos += passos; if (medindoTroca) m.PassosTroca += passos; }
        void Ir(Point alvo)
        {
            for (int tentativa = 0; tentativa < 3; tentativa++)
            {
                var acesso = f.Acesso(at, alvo);
                if (acesso == null) return;
                if (acesso.Value.Custo == 0) return;
                var (fim, passos) = g.Andar(f, at, acesso.Value.Alvo, acesso.Value.Custo, tentativa, ref at);
                Contar(passos);
                if (fim == FimTrecho.Chegou) return;
                m.Falhas++;
            }
            var caminho = f.Caminho(at, alvo);   // não achou três vezes: o menor caminho, contado (como uma aula)
            if (caminho.Count > 0) { Contar(caminho.Count - 1); at = caminho[^1]; }
        }

        foreach (Bloco b in plano)
        {
            HashSet<Point> conjunto = b.A == Atv.Colher ? maduros : secos;
            List<Point> Escopo() => conjunto.Where(p => b.Lav < 0 || lav[p] == b.Lav).ToList();
            if (Escopo().Count == 0) continue;
            if (ultima != null && ultima != b.A) m.Trocas++;
            ultima = b.A;
            int feitos = 0;
            List<Point> escopo;
            while ((b.Limite == 0 || feitos < b.Limite) && (escopo = Escopo()).Count > 0)
            {
                if (b.A == Atv.Regar)
                {
                    if (balde != null) { if (balde.Value != f.Inicio) { medindoTroca = true; } Ir(balde.Value); medindoTroca = false; balde = null; }
                    if (agua == 0) { Ir(f.Agua); m.Agua++; agua = tier.Agua; }
                    Point t = escopo.OrderBy(p => Fazenda.Dist(at, p)).ThenBy(p => p.Y).ThenBy(p => p.X).First();
                    IrNaLavoura(t);
                    medindoTroca = false;
                    Point d = new(Math.Sign(t.X - at.X), Math.Sign(t.Y - at.Y));
                    Point lado = new(-d.Y, d.X);
                    int meia = tier.Largura / 2;
                    for (int c = 0; c < tier.Comprimento && agua > 0; c++)
                        for (int w = -meia; w <= meia && agua > 0; w++)
                        {
                            Point p = new(t.X + d.X * c + lado.X * w, t.Y + d.Y * c + lado.Y * w);
                            if ((b.Lav < 0 || lav.GetValueOrDefault(p, -2) == b.Lav) && secos.Remove(p)) agua--;
                        }
                }
                else
                {
                    Point t = escopo.OrderBy(p => Fazenda.Dist(at, p)).ThenBy(p => p.Y).ThenBy(p => p.X).First();
                    IrNaLavoura(t);
                    if (balde == null) balde = at;   // precisa das mãos: larga o balde no chão, onde vai colher
                    maduros.Remove(t);
                    if (++bolsa >= Bolsa) { Ir(f.Bau); m.Bau++; bolsa = 0; }   // guardar no baú faz parte do bloco
                }
                feitos++;
            }
        }
        medindoTroca = false;
        if (bolsa > 0) { Ir(f.Bau); m.Bau++; }
        if (balde != null && balde.Value != f.Inicio) Ir(balde.Value);   // pega o balde e leva para casa
        Ir(f.Inicio);
        return m;
    }

    private static int Semente(int rep, int dia) => rep * 1000 + dia;

    public static void Ensaio(StringBuilder txt, StreamWriter csv)
    {
        txt.AppendLine("## Ensaio 5: o Cobre organiza o serviço (duas lavouras, 12 dias, 12 fazendas por linha)");
        txt.AppendLine();
        txt.AppendLine("Duas lavouras de 6x4 (metade madura a cada dia, todas secas), casa com o balde, água e baú num canto. " +
                       "Custo = passos andados no dia (média). \"Mais barato\" = o jeito com menos passos rodando os 12 dias com ele. " +
                       "\"Acertou\" = em quantas fazendas o golem terminou no jeito mais barato. \"Melhora\" = passos dos últimos 3 dias contra os do jeito do professor.");
        txt.AppendLine();
        txt.AppendLine("| Fazenda | Professor | Golem | O seu | Por atividade | Por lavoura | Mais barato | Estranhou no dia | Acertou | Ficou com | Melhora |");
        txt.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (bool longe in new[] { true, false })
            foreach (string prof in new[] { "bagunceiro", "atividade", "lavoura" })
                foreach (Tier tier in new[] { Tier.Todos[1], Tier.Todos[4] })
                {
                    var custo = new double[3];
                    int acertou = 0, reps = 0;
                    var estranhou = new List<int>();
                    var ficou = new int[3];
                    double ultimos = 0, doSeu = 0;
                    for (int giro = 0; giro < 4; giro++)
                        for (int sem = 0; sem < 3; sem++)
                        {
                            int rep = giro * 10 + sem;
                            var f = Fazenda.DuasLavouras(longe, giro);
                            var jeitos = Jeitos(prof, f);
                            // referência: cada jeito sozinho os 10 dias
                            var ref3 = new double[3];
                            for (int j = 0; j < 3; j++)
                            {
                                var g0 = new Golem(tier);
                                for (int dia = 1; dia <= Dias; dia++) ref3[j] += Executar(g0, f, jeitos[j], Semente(rep, dia)).Passos;
                                ref3[j] /= Dias;
                                custo[j] += ref3[j];
                            }
                            int melhor = Enumerable.Range(0, 3).OrderBy(j => ref3[j]).First();
                            // o golem que aprende
                            var g = new Golem(tier);
                            int atual = 0, conta = 0, diaEstranhou = 0;
                            var seus = new List<double>();
                            var fila = new Queue<int>();
                            var testes = new Dictionary<int, List<double>>();
                            bool decidiu = false;
                            var porDia = new List<int>();
                            for (int dia = 1; dia <= Dias; dia++)
                            {
                                int hoje = fila.Count > 0 ? fila.Dequeue() : atual;
                                var m = Executar(g, f, jeitos[hoje], Semente(rep, dia));
                                porDia.Add(m.Passos);
                                csv.WriteLine($"5,{(longe ? "longe" : "perto")},{prof},{tier.Nome},{giro},{sem},{dia},{NomeJeito[hoje]},{m.Passos},{m.PassosTroca},{m.Trocas},{m.Agua},{m.Bau},{m.Falhas}");
                                double porTarefa = m.Passos / (double)m.Tarefas;   // passos por tarefa: dias com mais colheita não parecem piores
                                if (hoje == 0 && atual == 0) seus.Add(porTarefa);
                                if (decidiu) continue;
                                if (testes.Count == 0 && fila.Count == 0 && hoje == 0)
                                {
                                    if (m.PassosTroca >= TrocaCara && ++conta >= tier.Limiar)
                                    {
                                        // balão "pensando" no fim do dia; a partir de amanhã, um jeito por dia
                                        diaEstranhou = dia;
                                        foreach (int j in new[] { 1, 2 }) if (j != IgualAoSeu(prof)) for (int k = 0; k < DiasDeTeste; k++) fila.Enqueue(j);
                                    }
                                }
                                else
                                {
                                    (testes.TryGetValue(hoje, out var lista) ? lista : testes[hoje] = new()).Add(porTarefa);
                                    if (fila.Count == 0)
                                    {
                                        double base0 = seus.Average();
                                        atual = 0;
                                        foreach (var kv in testes) if (kv.Value.Average() < base0 * (1 - Margem) && kv.Value.Average() < (atual == 0 ? base0 : testes[atual].Average())) atual = kv.Key;
                                        decidiu = true;   // se o seu era o melhor, volta para ele e esquece a ideia
                                    }
                                }
                            }
                            int final = atual;
                            int igual = IgualAoSeu(prof);
                            bool certo = final == melhor || (final == 0 && igual == melhor) || (final == igual && melhor == 0);
                            if (certo) acertou++;
                            reps++;
                            if (diaEstranhou > 0) estranhou.Add(diaEstranhou);
                            ficou[final]++;
                            ultimos += porDia.Skip(Dias - 3).Average();
                            doSeu += ref3[0];
                        }
                    string Fmt(double v) => (v / reps).ToString("0");
                    int barato = Enumerable.Range(0, 3).OrderBy(j => custo[j]).First();
                    string ficouTxt = string.Join(", ", Enumerable.Range(0, 3).Where(j => ficou[j] > 0).Select(j => $"{NomeJeito[j]} {ficou[j]}"));
                    string est = estranhou.Count == 0 ? "não estranhou" : $"{estranhou.Average():0.0} ({estranhou.Count}/{reps})";
                    txt.AppendLine($"| {(longe ? "lavouras longe" : "lavouras perto")} | {prof} | {tier.Nome} | {Fmt(custo[0])} | {Fmt(custo[1])} | {Fmt(custo[2])} | {NomeJeito[barato]} | {est} | {acertou}/{reps} | {ficouTxt} | {(1 - ultimos / doSeu) * 100:0}% |");
                    Console.Error.WriteLine($"{(longe ? "longe" : "perto")} {prof} {tier.Nome} ok");
                }
        txt.AppendLine();
    }
}
