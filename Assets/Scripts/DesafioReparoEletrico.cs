using System;

/// <summary>Regras dos tres reparos, sem dependencia do teclado ou da interface.</summary>
internal sealed class DesafioReparoEletrico
{
    internal const float InicioFaixaFio = 0.68f;
    internal const float FimFaixaFio = 0.90f;
    internal const float ToleranciaAlavanca = 0.13f;
    internal const string TerminalA = "K";
    internal const string TerminalB = "R";
    private static readonly string[,] Pares = { { TerminalA, TerminalB }, { TerminalA, "M" }, { "M", TerminalB } };

    internal float ProgressoFio { get; private set; }
    internal float PosicaoAlavanca { get; private set; }
    internal int CaboAlvo { get; }

    internal DesafioReparoEletrico(int caboAlvo, bool alavancaParaDireita)
    {
        CaboAlvo = caboAlvo;
        PosicaoAlavanca = alavancaParaDireita ? 0.78f : -0.78f;
    }

    internal string Terminal(int cabo, int lado) => Pares[(cabo + 3 - CaboAlvo) % 3, lado];

    internal void AvancarFio(float segundos) => ProgressoFio = Math.Min(1f, ProgressoFio + segundos / 1.8f);

    internal void ReiniciarFio() => ProgressoFio = 0f;

    internal void AjustarAlavanca(int direcao, float segundos)
    {
        PosicaoAlavanca = Math.Max(-1f, Math.Min(1f, PosicaoAlavanca + direcao * segundos));
    }

    internal bool FioNaFaixa => ProgressoFio >= InicioFaixaFio && ProgressoFio <= FimFaixaFio;
    internal bool AlavancaAlinhada => Math.Abs(PosicaoAlavanca) <= ToleranciaAlavanca;
    internal bool CaboCorreto(int cabo) => cabo == CaboAlvo;
}
