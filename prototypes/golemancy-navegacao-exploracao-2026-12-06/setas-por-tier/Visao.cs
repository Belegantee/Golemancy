// PROTOTYPE - NOT FOR PRODUCTION
using Microsoft.Xna.Framework;

namespace Setas;

internal record struct Perfil(int Raio, int Setores);
internal record struct Seta(double X, double Y, double Comprimento, bool Gargalo);
internal sealed class Visao
{
    private readonly Terreno mapa;
    private readonly Dictionary<(Point, Point, Point?, Perfil), Seta[]> cache = new();
    public Visao(Terreno mapa) => this.mapa = mapa;
    private static int D(Point a, Point b) => Math.Abs(a.X-b.X) + Math.Abs(a.Y-b.Y);
    public static bool Gargalo(Point p, Func<Point, bool> bloqueado)
    {
        var leste = new Point(1, 0);
        var sul = new Point(0, 1);
        return (bloqueado(p+leste) && bloqueado(p-leste)) || (bloqueado(p+sul) && bloqueado(p-sul));
    }

    // Linha entre os centros. Num canto exato, as duas casas laterais também precisam estar livres.
    public static bool Enxerga(Point de, Point ate, Func<Point, bool> livre)
    {
        int dx = Math.Abs(ate.X-de.X), dy = Math.Abs(ate.Y-de.Y);
        int sx = Math.Sign(ate.X-de.X), sy = Math.Sign(ate.Y-de.Y);
        int ix = 0, iy = 0;
        Point p = de;
        while (ix < dx || iy < dy)
        {
            int ordem = (2*ix+1)*dy - (2*iy+1)*dx;
            if (ordem == 0 && (!livre(p+new Point(sx,0)) || !livre(p+new Point(0,sy)))) return false;
            if (ordem <= 0) { p.X += sx; ix++; }
            if (ordem >= 0) { p.Y += sy; iy++; }
            if (p != ate && !livre(p)) return false;
        }
        return true;
    }

    public Seta[] Ler(Point de, Point alvo, Point? ultimoGargalo, Perfil perfil)
    {
        var chave = (de, alvo, ultimoGargalo, perfil);
        if (cache.TryGetValue(chave, out var prontas)) return prontas;
        var livres = new List<Point>();
        var bloqueios = new HashSet<Point>();
        int r = perfil.Raio;
        for (int y = -r; y <= r; y++)
        for (int x = -r; x <= r; x++)
        {
            if (x*x+y*y > r*r || (x == 0 && y == 0)) continue;
            Point fim = de + new Point(x,y);
            if (!Enxerga(de, fim, mapa.Livre)) continue;
            if (mapa.Livre(fim)) livres.Add(fim);
            else bloqueios.Add(fim);
        }
        var candidatas = livres.Select(fim =>
        {
            double x = fim.X-de.X, y = fim.Y-de.Y, comprimento = Math.Sqrt(x*x+y*y);
            bool abertura = fim != ultimoGargalo && Gargalo(fim, bloqueios.Contains);
            // Prioridade fixa, baseada só no chão visível, no destino e na última travessia.
            int classe = fim == alvo ? 2 : abertura ? 1 : 0;
            double nota = D(de, alvo) - D(fim, alvo) + 0.30 * comprimento;
            double angulo = Math.Atan2(y,x);
            return (classe, nota, comprimento, angulo, abertura);
        }).OrderByDescending(v => v.classe).ThenByDescending(v => v.nota).ThenByDescending(v => v.comprimento);
        var setas = new List<Seta>();
        foreach (var c in candidatas)
        {
            double setor = 2*Math.PI/perfil.Setores;
            double a = setor*Math.Round(c.angulo/setor, MidpointRounding.AwayFromZero);
            double x = Math.Cos(a), y = Math.Sin(a);
            if (setas.Any(s => s.X*x+s.Y*y > 0.51)) continue;
            setas.Add(new Seta(x,y,c.comprimento,c.abertura));
            if (setas.Count == 2) break;
        }
        return cache[chave] = setas.ToArray();
    }
}
