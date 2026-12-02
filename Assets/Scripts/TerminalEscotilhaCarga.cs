using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>O terminal intacto recolhe os containers e abre/fecha a escotilha.</summary>
public sealed class TerminalEscotilhaCarga : InteragivelCenario
{
    [SerializeField] private PuzzleEletrica puzzle;
    [SerializeField] private bool avariado;
    [SerializeField] private string chaveQueda = "carga.escotilha.containers_recolhidos";
    [SerializeField] private string chaveFechada = "carga.escotilha.fechada";
    [SerializeField] private GameObject tampa;
    [SerializeField] private GameObject[] containersSobreEscotilha = new GameObject[0];
    [SerializeField] private GameObject[] plataformasNoPoco = new GameObject[0];
    [SerializeField] private AudioClip somDaQueda;
    [SerializeField, Range(0f, 1f)] private float volumeDaQueda = 0.5f;
    private bool ocupado;

    private bool Recolhidos => EstadoMundo.EstaConcluido(chaveQueda);
    private bool Fechada => EstadoMundo.EstaConcluido(chaveFechada);

    private void Start()
    {
        if (puzzle == null) puzzle = FindFirstObjectByType<PuzzleEletrica>();
        SincronizarCena();
    }

    public override string ObterTextoInteracao()
    {
        if (avariado) return "Terminal quebrado.";
        if (puzzle == null || !puzzle.CircuitoCompleto) return "Terminal sem energia.";
        if (ocupado) return "Aguarde...";
        if (!Recolhidos) return "[E] Recolher containers e abrir a escotilha";
        return Fechada ? "Escotilha fechada" : "[E] Fechar escotilha para atravessar";
    }

    public override void Interagir()
    {
        if (!PodeInteragir || avariado || ocupado || puzzle == null || !puzzle.CircuitoCompleto) return;
        if (!Recolhidos) StartCoroutine(SequenciaQueda());
        else if (!Fechada)
        {
            EstadoMundo.MarcarConcluido(chaveFechada);
            SincronizarCena();
        }
    }

    private IEnumerator SequenciaQueda()
    {
        ocupado = true;
        if (GameplayState.Instancia != null)
            GameplayState.Instancia.Bloquear(GameplayBlockReason.TransicaoCena);
        GameObject tela = new GameObject("Corte da escotilha", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(Image));
        tela.transform.SetParent(transform, false);
        Canvas canvas = tela.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1100;
        RectTransform rect = tela.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        tela.GetComponent<Image>().color = Color.black;
        CanvasGroup grupo = tela.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;

        for (float tempo = 0f; tempo < 0.45f; tempo += Time.unscaledDeltaTime)
        {
            grupo.alpha = Mathf.Clamp01(tempo / 0.45f);
            yield return null;
        }
        grupo.alpha = 1f;
        EstadoMundo.MarcarConcluido(chaveQueda);
        SincronizarCena();
        if (somDaQueda != null)
            AudioSource.PlayClipAtPoint(somDaQueda, transform.position, volumeDaQueda);
        yield return new WaitForSecondsRealtime(somDaQueda != null ? Mathf.Max(1f, somDaQueda.length) : 1.2f);

        for (float tempo = 0f; tempo < 0.45f; tempo += Time.unscaledDeltaTime)
        {
            grupo.alpha = 1f - Mathf.Clamp01(tempo / 0.45f);
            yield return null;
        }
        Destroy(tela);
        if (GameplayState.Instancia != null)
            GameplayState.Instancia.Liberar(GameplayBlockReason.TransicaoCena);
        ocupado = false;
    }

    private void OnDisable()
    {
        if (ocupado && GameplayState.Instancia != null)
            GameplayState.Instancia.Liberar(GameplayBlockReason.TransicaoCena);
        ocupado = false;
    }

    private void SincronizarCena()
    {
        bool recolhidos = Recolhidos;
        if (tampa != null) tampa.SetActive(!recolhidos || Fechada);
        foreach (GameObject container in containersSobreEscotilha)
            if (container != null) container.SetActive(!recolhidos);
        foreach (GameObject plataforma in plataformasNoPoco)
            if (plataforma != null) plataforma.SetActive(recolhidos && !Fechada);
    }
}
