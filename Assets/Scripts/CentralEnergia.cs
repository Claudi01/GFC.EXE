using UnityEngine;

public class CentralEnergia : InteragivelCenario
{
    public PuzzleEletrica puzzle;

    public override string ObterTextoInteracao()
    {
        if (puzzle == null || !puzzle.ValidarConfiguracao(out _)) return "Central sem configuracao";
        if (puzzle.CircuitoCompleto) return "Energia restabelecida";
        if (puzzle.DiagnosticoIniciado)
            return $"Diagnostico em andamento: {puzzle.Reparadas}/{puzzle.TotalDefeituosas} armario(s) reparado(s).";
        return "[E] Iniciar diagnostico  |  Manual ao lado";
    }

    public override void Interagir()
    {
        if (PodeInteragir && puzzle != null) puzzle.IniciarDiagnostico();
    }
}
