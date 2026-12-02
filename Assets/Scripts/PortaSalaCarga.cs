using System.Collections;
using UnityEngine;

/// <summary>Porta da pessoa que pediu ajuda; a fechadura libera com o circuito completo.</summary>
public sealed class PortaSalaCarga : InteragivelCenario
{
    [SerializeField] private PuzzleEletrica puzzle;
    [SerializeField] private string chaveAberta = "carga.sala_resgate.porta_aberta";
    [SerializeField] private float anguloAberto = -100f;
    [SerializeField] private float duracaoAbertura = 0.7f;
    private Quaternion rotacaoFechada;
    private bool abrindo;

    private void Start()
    {
        if (puzzle == null) puzzle = FindFirstObjectByType<PuzzleEletrica>();
        rotacaoFechada = transform.localRotation;
        if (EstadoMundo.EstaConcluido(chaveAberta))
            transform.localRotation = rotacaoFechada * Quaternion.Euler(0f, anguloAberto, 0f);
    }

    public override string ObterTextoInteracao()
    {
        if (abrindo || EstadoMundo.EstaConcluido(chaveAberta)) return string.Empty;
        return puzzle != null && puzzle.CircuitoCompleto
            ? "[E] Abrir a sala de onde veio o pedido de ajuda"
            : "Porta trancada. Precisa de energia.";
    }

    public override void Interagir()
    {
        if (!PodeInteragir || abrindo || EstadoMundo.EstaConcluido(chaveAberta)) return;
        if (puzzle == null || !puzzle.CircuitoCompleto)
        {
            CargaNarrativa.Atual?.MostrarLegenda("A fechadura não responde sem energia.", 3f);
            return;
        }
        EstadoMundo.MarcarConcluido(chaveAberta);
        StartCoroutine(Abrir());
    }

    private IEnumerator Abrir()
    {
        abrindo = true;
        Quaternion inicio = transform.localRotation;
        Quaternion destino = rotacaoFechada * Quaternion.Euler(0f, anguloAberto, 0f);
        for (float t = 0f; t < duracaoAbertura; t += Time.deltaTime)
        {
            transform.localRotation = Quaternion.Slerp(inicio, destino,
                Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duracaoAbertura)));
            yield return null;
        }
        transform.localRotation = destino;
        abrindo = false;
    }
}
