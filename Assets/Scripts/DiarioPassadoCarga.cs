using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Ponto de transicao do diario para a cena do passado, quando ela existir.</summary>
public sealed class DiarioPassadoCarga : InteragivelCenario
{
    [SerializeField] private string cenaPassado = "";
    [SerializeField] private string chaveLido = "carga.sala_resgate.diario_lido";
    private bool emTransicao;

    public override string ObterTextoInteracao() => emTransicao ? string.Empty : "[E] Abrir diário";

    public override void Interagir()
    {
        if (!PodeInteragir || emTransicao) return;
        StartCoroutine(Transicao());
    }

    private IEnumerator Transicao()
    {
        emTransicao = true;
        EstadoMundo.MarcarConcluido(chaveLido);
        GameplayState.Instancia?.Bloquear(GameplayBlockReason.TransicaoCena);
        GameObject tela = new GameObject("Memória do diário", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(Image));
        Canvas canvas = tela.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1200;
        RectTransform rect = tela.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        tela.GetComponent<Image>().color = Color.black;
        CanvasGroup grupo = tela.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;
        for (float t = 0f; t < 0.8f; t += Time.unscaledDeltaTime)
        {
            grupo.alpha = Mathf.Clamp01(t / 0.8f);
            yield return null;
        }
        grupo.alpha = 1f;
        if (!string.IsNullOrWhiteSpace(cenaPassado) && Application.CanStreamedLevelBeLoaded(cenaPassado))
        {
            SceneManager.LoadScene(cenaPassado);
            yield break;
        }
        Debug.Log("[GFC_CARGA] Diário acionado. A cena do passado ainda será criada.", this);
        yield return new WaitForSecondsRealtime(1f);
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime)
        {
            grupo.alpha = 1f - Mathf.Clamp01(t / 0.5f);
            yield return null;
        }
        Destroy(tela);
        GameplayState.Instancia?.Liberar(GameplayBlockReason.TransicaoCena);
        emTransicao = false;
    }

    private void OnDisable()
    {
        if (emTransicao) GameplayState.Instancia?.Liberar(GameplayBlockReason.TransicaoCena);
    }
}
