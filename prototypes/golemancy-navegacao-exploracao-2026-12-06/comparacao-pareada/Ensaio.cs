// PROTOTYPE - NOT FOR PRODUCTION
using System.Globalization;
using GolemancyApprentice;
using Microsoft.Xna.Framework;

namespace Comparacao;

internal static class Ensaio
{
    private static readonly string[] casos = { "livre", "L4", "L10", "L16", "troca", "atalho", "fechado" };
    private static readonly string[] modos = { "instalada", "instalada-fria", "local", "sensor-zero", "sensor-treinado" };

    private sealed record Resultado(string Fim, int Decisoes, int Revisitas, int Esperas, int Inversoes,
        int Sugestoes, int Pistas, int PrimeiraAbertura, int Trechos, ulong Trilha);
    private sealed record Linha(string Caso, int Giro, int Seed, int Dia, string Modo, Resultado R);

    // Uma demonstração de caminhada por noite em outro mapa. O rótulo é o passo visto pelo aprendiz.
    private static double[] Aulas()
    {
        var p = new PoliticaDoEnsaio { Sensor = true };
        var mapa = new Fazenda("aula", 0, 1);
        var pesos = new List<double> { p.Peso };
        for (int dia = 1; dia <= 3; dia++)
        {
            p.SetLocation("Aula");
            p.Reset();
            p.IniciarTrecho(dia);
            Point at = mapa.Inicio;
            Point alvo = new(4, 12);
            Point[] quinas = { new(7, 3), new(7, 12), alvo };
            foreach (Point quina in quinas)
            while (at != quina)
            {
                Point proximo = at + new Point(Math.Sign(quina.X - at.X), Math.Sign(quina.Y - at.Y));
                if (!mapa.Passa(proximo) || Fazenda.Dist(at, proximo) != 1) throw new Exception("Aula inválida.");
                at = p.Choose(at, alvo, 0, mapa.Ler, -1, mapa.Portao, proximo);
            }
            p.Estudar();
            pesos.Add(p.Peso);
        }
        return pesos.ToArray();
    }

    private static Resultado Rodar(PoliticaDoEnsaio p, Fazenda mapa, int seed, ConferenciaDll dll)
    {
        Point at = mapa.Inicio;
        int decisoes = 0, revisitas = 0, esperas = 0, inversoes = 0, sugestoes = 0, pistas = 0;
        int primeira = -1, completos = 0;
        ulong trilha = 14695981039346656037UL;
        Resultado Fim(string fim) => new(fim, decisoes, revisitas, esperas, inversoes,
            sugestoes, pistas, primeira, completos, trilha);
        foreach (Point tarefa in new[] { mapa.Canteiro, mapa.Agua })
        {
            var acesso = mapa.Acesso(at, tarefa);
            if (acesso == null) return Fim("sem-caminho");
            var (alvo, custo) = acesso.Value;
            int melhor = Fazenda.Dist(at, alvo), repetidos = 0, saldo = 3 * custo + 16;
            var vistos = new HashSet<Point>();
            Point? anterior = null;
            p.IniciarTrecho(seed + completos);
            dll?.Preparar(mapa, seed + completos);
            while (at != alvo)
            {
                int distancia = Fazenda.Dist(at, alvo);
                bool nova = vistos.Add(at);
                if (distancia < melhor) repetidos = 0;
                else if (!nova) repetidos++;
                melhor = Math.Min(distancia, melhor);
                if (repetidos >= 16 || saldo-- <= 0)
                    return Fim(repetidos >= 16 ? "repeticao" : "orcamento");
                Point prox = p.Choose(at, alvo, 0, mapa.Ler, -1, mapa.Portao);
                dll?.Conferir(at, alvo, prox);
                if (!mapa.Passa(prox) || Fazenda.Dist(at, prox) > 1) throw new Exception("Passo ilegal.");
                decisoes++;
                if (prox == at) esperas++;
                if (vistos.Contains(prox)) revisitas++;
                if (prox != at && anterior == prox) inversoes++;
                if (primeira < 0 && mapa.NovaAbertura == prox) primeira = decisoes;
                if (prox != at) anterior = at;
                sugestoes += p.Sugestoes; pistas += p.Pistas;
                trilha = unchecked((trilha ^ (uint)(prox.X * 64 + prox.Y + 1)) * 1099511628211UL);
                at = prox;
            }
            completos++;
        }
        return Fim("completo");
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        // [DLL real ou "-"] [CSV bruto opcional]
        var dll = args.Length > 0 && args[0] != "-" ? new ConferenciaDll(args[0]) : null;
        var pesos = Aulas();
        Console.WriteLine("Peso da pista após 0, 1, 2 e 3 noites: " +
            string.Join(" / ", pesos.Select(x => x.ToString("F4"))));
        var linhas = new List<Linha>();
        foreach (string caso in casos)
        for (int giro = 0; giro < 4; giro++)
        for (int repeticao = 0; repeticao < 20; repeticao++)
        foreach (string modo in modos)
        {
            var p = new PoliticaDoEnsaio { BuscaConhecida = modo.StartsWith("instalada"),
                Sensor = modo.StartsWith("sensor"), Peso = modo == "sensor-treinado" ? pesos[^1] : 0 };
            p.SetLocation("Farm");
            var real = modo == "instalada" ? dll : null;
            real?.Limpar();
            int seed = 1000 + 2 * repeticao;
            for (int dia = 1; dia <= 3; dia++)
            {
                if (modo == "instalada-fria") { p.ClearMap(); p.SetLocation("Farm"); }
                p.Reset();
                real?.Amanhecer();
                var mapa = new Fazenda(caso, giro, dia);
                var r = Rodar(p, mapa, seed, real);
                if (caso == "fechado" && dia >= 2 && (r.Decisoes != 0 || r.Fim != "sem-caminho"))
                    throw new Exception("Falha ao recusar alvo inacessível.");
                linhas.Add(new(caso, giro, seed, dia, modo, r));
            }
        }
        foreach (var par in linhas.GroupBy(l => (l.Caso, l.Giro, l.Seed, l.Dia)))
            if (par.Single(l => l.Modo == "local").R != par.Single(l => l.Modo == "sensor-zero").R)
                throw new Exception("Habilitar o sensor com peso zero alterou a trajetória ou o resultado.");
        if (args.Length > 1)
        {
            using var csv = File.CreateText(args[1]);
            csv.WriteLine("caso,giro,seed,dia,modo,fim,decisoes,revisitas,esperas,inversoes,sugestoes,pistas,primeira_abertura,trechos");
            foreach (var (c,g,s,d,m,r) in linhas)
                csv.WriteLine($"{c},{g},{s},{d},{m},{r.Fim},{r.Decisoes},{r.Revisitas},{r.Esperas},{r.Inversoes},{r.Sugestoes},{r.Pistas},{r.PrimeiraAbertura},{r.Trechos}");
        }
        Console.WriteLine($"Episódios={linhas.Count}; decisões conferidas contra a DLL={dll?.Passos ?? 0}.");
        Console.WriteLine("caso dia modo completos/80 decisoes_medias_todos revisitas_medias_todos sugestoes pistas usou_abertura primeira_decisao_mediana");
        foreach (var grupo in linhas.Where(l => l.Modo != "sensor-zero").GroupBy(l => (l.Caso, l.Dia, l.Modo)))
        {
            var r = grupo.Select(l => l.R).ToArray();
            int[] abriu = r.Where(x => x.PrimeiraAbertura >= 0).Select(x => x.PrimeiraAbertura).OrderBy(x => x).ToArray();
            string mediana = abriu.Length == 0 ? "-" : ((abriu[(abriu.Length-1)/2] + abriu[abriu.Length/2])/2.0).ToString("F1");
            Console.WriteLine($"{grupo.Key.Caso} {grupo.Key.Dia} {grupo.Key.Modo} {r.Count(x => x.Fim == "completo")} {r.Average(x => x.Decisoes):F1} {r.Average(x => x.Revisitas):F1} {r.Sum(x => x.Sugestoes)} {r.Sum(x => x.Pistas)} {abriu.Length} {mediana}");
        }
    }
}
