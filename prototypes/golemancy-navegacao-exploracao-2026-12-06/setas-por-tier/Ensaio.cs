// PROTOTYPE - NOT FOR PRODUCTION
using System.Globalization;
using GolemancyApprentice;
using Microsoft.Xna.Framework;

namespace Setas;

internal static class Ensaio
{
    private record Faixa(string Nome, Perfil Olhos);
    private static readonly Faixa[] tiers = { new("Pedra",new(2,4)), new("Cobre",new(4,6)),
        new("Ferro",new(7,8)), new("Ouro",new(11,12)), new("Iridio",new(18,16)) };
    private record Resultado(int Cruzou, int Passos, int Trechos, int Repeticoes);
    private static int Professor(Terreno mapa, Point at, Point alvo, Random rng)
    {
        var custos = mapa.Custos(alvo);
        var opcoes = Enumerable.Range(0,4).Where(m => custos.GetValueOrDefault(at+Terreno.Passos[m],999) == custos[at]-1).ToArray();
        return opcoes[rng.Next(opcoes.Length)];
    }

    private static void Treinar(Cerebro rede)
    {
        var rng = new Random(2761);
        var dados = new List<(Cerebro.Avaliacao A,int Rotulo)>();
        foreach (int dist in new[] { 0,3,6,9,13 })
        for (int giro=0; giro<4; giro++)
        foreach (bool beco in dist == 0 ? new[] { false } : new[] { false,true })
        {
            var mapa = new Terreno("aula",dist,giro,beco);
            var visao = new Visao(mapa);
            foreach (var tier in tiers)
            foreach (string modo in new[] { "direcao","completo" })
            foreach (bool volta in new[] { false,true })
            {
                Point at = volta ? mapa.Fim : mapa.Inicio, alvo = volta ? mapa.Inicio : mapa.Fim;
                var passada = new Passada();
                for (int t=0; at != alvo && t<140; t++)
                {
                    var a = rede.Avaliar(mapa,visao,at,alvo,passada,tier.Olhos,modo);
                    int mov = Professor(mapa,at,alvo,rng);
                    dados.Add((a,mov));
                    if (rng.NextDouble()<0.15) mov = a.Movimentos[rng.Next(a.Movimentos.Count)];
                    at += Terreno.Passos[mov];
                    passada.Registrar(mapa,at,mov);
                }
            }
        }
        for (int epoca=0; epoca<8; epoca++)
        {
            for (int i=dados.Count-1; i>0; i--)
            {
                int j = rng.Next(i+1);
                (dados[i],dados[j]) = (dados[j],dados[i]);
            }
            foreach (var (a,m) in dados) rede.TreinarSetas(a,m);
        }
        Console.WriteLine($"Amostras sintéticas de treino: {dados.Count}");
    }

    private static Resultado Rodar(Terreno mapa, Visao visao, Cerebro rede, Perfil perfil, string modo,
        int seed, Lembrancas pessoal, bool pratica = false, bool aula = false, PoliticaDoEnsaio instalada = null, bool corretiva = false)
    {
        var rng = new Random(seed);
        Point at = mapa.Inicio;
        int total=0, cruzou=-1, completos=0, repeticoes=0;
        var passada = new Passada();
        instalada?.ClearMap();
        instalada?.SetLocation("Farm");
        foreach (Point alvo in new[] { mapa.Fim,mapa.Inicio })
        {
            int melhor = Math.Abs(alvo.X-at.X)+Math.Abs(alvo.Y-at.Y);
            int saldo = 3*mapa.Custos(alvo)[at]+16, repetidos=0;
            var vistos = new HashSet<Point>();
            var trajeto = new List<(Point,int)>();
            passada.UltimoGargalo = null;
            instalada?.IniciarTrecho(seed+completos);
            rng = new Random(seed+completos);
            while (at != alvo)
            {
                int dist = Math.Abs(alvo.X-at.X)+Math.Abs(alvo.Y-at.Y);
                bool nova = vistos.Add(at);
                if (dist < melhor) repetidos=0;
                else if (!nova) repetidos++;
                melhor = Math.Min(dist,melhor);
                if (saldo-- <= 0 || repetidos >= 16) return new(cruzou,total,completos,repeticoes);
                int m;
                if (aula)
                {
                    m = Professor(mapa,at,alvo,rng);
                    if (corretiva)
                    {
                        var a = rede.Avaliar(mapa,visao,at,alvo,passada,perfil,modo);
                        pessoal.Corrigir(at,alvo,m,rede.ChanceDuranteAula(a,pessoal.Ler(at,alvo),m));
                    }
                }
                else if (instalada != null)
                {
                    Point destino = instalada.Choose(at,alvo,0,mapa.Ler,-1,_=>false);
                    m = Array.IndexOf(Terreno.Passos,destino-at);
                }
                else
                {
                    var a = rede.Avaliar(mapa,visao,at,alvo,passada,perfil,modo);
                    m = rede.Escolher(a,pessoal.Ler(at,alvo),rng.NextDouble());
                }
                Point prox = at+Terreno.Passos[m];
                if (!mapa.Livre(prox)) throw new Exception("Passo ilegal.");
                trajeto.Add((at,m));
                total++;
                if (vistos.Contains(prox)) repeticoes++;
                if (cruzou<0 && at==mapa.Saida && prox==mapa.Exterior) cruzou=total;
                at=prox;
                passada.Registrar(mapa,at,m);
            }
            completos++;
            if (pratica || (aula && !corretiva)) pessoal.Aprender(trajeto,alvo);
        }
        return new(cruzou,total,completos,repeticoes);
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length != 1) throw new ArgumentException("Informe o caminho do CSV de saída.");
        var rede = new Cerebro();
        float[] prova = rede.ProvaDaBase();
        Treinar(rede);
        if (args[0] == "--rastro")
        {
            var mapa = new Terreno("rastro",16,0);
            var visao = new Visao(mapa);
            var passada = new Passada();
            var f = tiers[^1].Olhos;
            var rng = new Random(2000);
            var at = mapa.Inicio;
            for (int i=0; i<30; i++)
            {
                var a = rede.Avaliar(mapa,visao,at,mapa.Fim,passada,f,"completo");
                var setas = visao.Ler(at,mapa.Fim,passada.UltimoGargalo,f);
                var chances = rede.Chances(a,null);
                int m = rede.Escolher(a,null,rng.NextDouble());
                Console.WriteLine($"{i} {at} {string.Join('/',setas.Select(s=>$"{s.X:F1},{s.Y:F1},{s.Comprimento:F1},{s.Gargalo}"))} {string.Join('/',a.Movimentos.Select((mov,k)=>$"{mov}={a.Base[k]:G2}>{chances[k]:G2}"))} passo={m}");
                at += Terreno.Passos[m];
                passada.Registrar(mapa,at,m);
            }
            return;
        }
        var referencia = new PoliticaDoEnsaio { BuscaConhecida = true };
        using var csv = File.CreateText(args[0]);
        csv.WriteLine("mapa,giro,seed,tier,raio,setores,modo,historico,cruzou_na_decisao,decisoes,trechos,revisitas,otimo_saida");
        foreach (var (nome,dist,beco) in new[] { ("livre",0,false),("L4",4,false),("L10",10,false),
            ("L16",16,false),("beco",12,true),("L14-reserva",14,false) })
        for (int giro=0; giro<4; giro++)
        {
            var mapa = new Terreno(nome,dist,giro,beco);
            var visao = new Visao(mapa);
            int otimo = mapa.Exterior is Point fora ? mapa.Custos(fora)[mapa.Inicio] : 0;
            for (int s=0; s<12; s++)
            {
                int seed=2000+s*37;
                void Gravar(Faixa f,string modo,string fase,Resultado r) =>
                    csv.WriteLine($"{nome},{giro},{seed},{f.Nome},{f.Olhos.Raio},{f.Olhos.Setores},{modo},{fase},{r.Cruzou},{r.Passos},{r.Trechos},{r.Repeticoes},{otimo}");
                var controle = new Lembrancas();
                Gravar(tiers[0],"instalada","frio",Rodar(mapa,visao,rede,tiers[0].Olhos,"sem",seed,controle,instalada:referencia));
                Gravar(tiers[0],"sem","frio",Rodar(mapa,visao,rede,tiers[0].Olhos,"sem",seed,controle));
                foreach (var f in tiers.Concat(new[] { new Faixa("curto-fino",new(2,16)), new Faixa("longo-grosso",new(18,4)) }))
                {
                    foreach (string modo in new[] { "direcao","completo" })
                        Gravar(f,modo,"frio",Rodar(mapa,visao,rede,f.Olhos,modo,seed,controle));
                    if (!tiers.Contains(f)) continue;
                    var pratica = new Lembrancas();
                    var aulas = new Lembrancas();
                    var correcoes = new Lembrancas();
                    for (int dia=1; dia<=6; dia++)
                    {
                        Rodar(mapa,visao,rede,f.Olhos,"completo",seed+10000*dia,pratica,pratica:true);
                        if (dia<=3 && Rodar(mapa,visao,rede,f.Olhos,"completo",seed+10000*dia,aulas,aula:true).Trechos!=2)
                            throw new Exception("A demonstração não completou o trajeto.");
                        if (Rodar(mapa,visao,rede,f.Olhos,"completo",seed+10000*dia,correcoes,aula:true,corretiva:true).Trechos!=2)
                            throw new Exception("A aula corretiva não completou o trajeto.");
                        if (dia==1 || dia==3 || dia==6)
                            Gravar(f,"completo","correcao"+dia,Rodar(mapa,visao,rede,f.Olhos,"completo",seed,correcoes));
                        if (dia==1 || dia==3 || dia==6)
                            Gravar(f,"completo","pratica"+dia,Rodar(mapa,visao,rede,f.Olhos,"completo",seed,pratica));
                        if (dia==1 || dia==3)
                            Gravar(f,"completo","aula"+dia,Rodar(mapa,visao,rede,f.Olhos,"completo",seed,aulas));
                    }
                }
            }
        }
        if (!prova.SequenceEqual(rede.ProvaDaBase())) throw new Exception("As notas da rede original mudaram.");
        Console.WriteLine("64 notas da rede de passos idênticas antes e depois do ensaio.");
    }
}
