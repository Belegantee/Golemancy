// PROTOTYPE - NOT FOR PRODUCTION
using System.Linq.Expressions;
using System.Reflection;
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;

namespace Comparacao;

// Chama o binário instalado com as mesmas leituras e sorteios. Nunca grava em Mods.
internal sealed class ConferenciaDll
{
    private readonly Type tipo;
    private readonly object politica;
    private readonly FieldInfo rng;
    private readonly MethodInfo escolher;
    private Delegate leitor;
    public int Passos { get; private set; }

    public ConferenciaDll(string caminho)
    {
        tipo = Assembly.LoadFrom(Path.GetFullPath(caminho)).GetType("GolemancyApprentice.StepPolicy", true);
        politica = Activator.CreateInstance(tipo, true);
        rng = tipo.GetField("rng", BindingFlags.NonPublic | BindingFlags.Instance);
        escolher = tipo.GetMethod("Choose");
    }

    public void Amanhecer() => tipo.GetMethod("Reset").Invoke(politica, null);

    public void Limpar()
    {
        tipo.GetMethod("ClearMap").Invoke(politica, null);
        tipo.GetMethod("SetLocation").Invoke(politica, new object[] { "Farm" });
    }

    public void Preparar(Fazenda mapa, int seed)
    {
        rng.SetValue(politica, new Random(seed));
        Type callback = escolher.GetParameters()[3].ParameterType;
        Type terreno = callback.GenericTypeArguments[1];
        if (!Enum.GetValues<Tl>().All(v => Enum.GetName(terreno, (int)v) == v.ToString()))
            throw new InvalidOperationException("Terrenos incompatíveis com a DLL.");
        var ponto = Expression.Parameter(typeof(Point));
        var ler = Expression.Call(Expression.Constant(mapa), nameof(Fazenda.Ler), null, ponto);
        leitor = Expression.Lambda(callback, Expression.Convert(Expression.Convert(ler, typeof(int)), terreno), ponto).Compile();
    }

    public void Conferir(Point de, Point alvo, Point esperado)
    {
        var real = (Point)escolher.Invoke(politica, new object[] { de, alvo, 0, leitor, -1 });
        if (real != esperado)
            throw new InvalidOperationException($"A DLL escolheu {real} em {de}, o ensaio escolheu {esperado}.");
        Passos++;
    }
}
