using System;
using System.Collections.Generic;

public enum TipoDefeitoEletrico
{
    Nenhum = 0,
    FioRompido = 1,
    AlavancaDesalinhada = 2,
    LigacaoIndevida = 3
}

public enum EstadoArmarioEletrico
{
    Desligado,
    SemAlimentacao,
    Funcionando,
    FioRompido,
    AlavancaDesalinhada,
    LigacaoIndevida
}

/// <summary>Sorteio e continuidade do circuito, independentes dos objetos da cena.</summary>
public static class CircuitoEletrico
{
    public const int QuantidadeTipos = 3;
    public const int MinimoDefeitos = 4;
    public const int MaximoDefeitos = 6;
    public const int LimitePorTipo = 3;

    public static TipoDefeitoEletrico[] Sortear(int total, int semente, int maximoPorTipo = LimitePorTipo)
    {
        if (maximoPorTipo < 2 || maximoPorTipo > LimitePorTipo)
            throw new ArgumentOutOfRangeException(nameof(maximoPorTipo));
        if (total < MaximoDefeitos)
            throw new ArgumentOutOfRangeException(nameof(total), "O circuito precisa comportar o total maximo de defeitos.");

        var sorteio = new Random(semente);
        int quantidadeTotal = sorteio.Next(MinimoDefeitos, MaximoDefeitos + 1);
        var indices = new int[total];
        for (int i = 0; i < total; i++) indices[i] = i;
        for (int i = total - 1; i > 0; i--)
        {
            int outro = sorteio.Next(i + 1);
            int anterior = indices[i];
            indices[i] = indices[outro];
            indices[outro] = anterior;
        }

        var resultado = new TipoDefeitoEletrico[total];
        var quantidades = new int[QuantidadeTipos + 1];
        var tiposDisponiveis = new List<TipoDefeitoEletrico>(QuantidadeTipos);
        for (int i = 0; i < QuantidadeTipos; i++)
        {
            var tipo = (TipoDefeitoEletrico)(i + 1);
            resultado[indices[i]] = tipo;
            quantidades[(int)tipo] = 1;
            tiposDisponiveis.Add(tipo);
        }

        for (int i = QuantidadeTipos; i < quantidadeTotal; i++)
        {
            int indiceTipo = sorteio.Next(tiposDisponiveis.Count);
            TipoDefeitoEletrico tipo = tiposDisponiveis[indiceTipo];
            resultado[indices[i]] = tipo;
            if (++quantidades[(int)tipo] == maximoPorTipo)
                tiposDisponiveis.RemoveAt(indiceTipo);
        }
        return resultado;
    }

    public static EstadoArmarioEletrico[] Avaliar(TipoDefeitoEletrico[] defeitos, bool diagnosticoIniciado, bool[] reparadas)
    {
        if (defeitos == null) throw new ArgumentNullException(nameof(defeitos));
        if (reparadas == null || reparadas.Length != defeitos.Length)
            throw new ArgumentException("A lista de reparos precisa corresponder aos armarios.", nameof(reparadas));

        var estados = new EstadoArmarioEletrico[defeitos.Length];
        bool passagem = diagnosticoIniciado;
        for (int i = 0; i < defeitos.Length; i++)
        {
            if (!Enum.IsDefined(typeof(TipoDefeitoEletrico), defeitos[i]))
                throw new ArgumentException("Tipo de defeito desconhecido.", nameof(defeitos));
            if (!diagnosticoIniciado) estados[i] = EstadoArmarioEletrico.Desligado;
            else if (!passagem) estados[i] = EstadoArmarioEletrico.SemAlimentacao;
            else if (reparadas[i] || defeitos[i] == TipoDefeitoEletrico.Nenhum)
                estados[i] = EstadoArmarioEletrico.Funcionando;
            else
            {
                switch (defeitos[i])
                {
                    case TipoDefeitoEletrico.FioRompido: estados[i] = EstadoArmarioEletrico.FioRompido; break;
                    case TipoDefeitoEletrico.AlavancaDesalinhada: estados[i] = EstadoArmarioEletrico.AlavancaDesalinhada; break;
                    default: estados[i] = EstadoArmarioEletrico.LigacaoIndevida; break;
                }
                passagem = false;
            }
        }
        return estados;
    }
}
