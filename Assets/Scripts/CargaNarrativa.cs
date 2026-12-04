using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Iluminacao e legendas da Area de Carga, limitadas a esta cena.</summary>
public sealed class CargaNarrativa : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegistrarCena()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (cena.name != "Aréa de Carga" || FindFirstObjectByType<CargaNarrativa>() != null) return;
        GameObject controlador = new GameObject("Fluxo_Carga");
        SceneManager.MoveGameObjectToScene(controlador, cena);
        controlador.AddComponent<CargaNarrativa>();
    }

    public static CargaNarrativa Atual { get; private set; }

    [SerializeField] private PuzzleEletrica puzzle;
    [SerializeField] private string chaveChamado = "carga.radio.chamado";
    [SerializeField] private Color ambienteComEnergia = new Color(0.15f, 0.18f, 0.21f);
    [SerializeField, Min(0f)] private float intensidadeLuminarias = 1.3f;

    private Light[] luzesOriginais;
    private bool[] estadosOriginais;
    private Light[] luminarias;
    private Material ceuOriginal;
    private AmbientMode modoOriginal;
    private Color ambienteOriginal;
    private float reflexoOriginal;
    private Camera cameraJogador;
    private CameraClearFlags cameraFlagsOriginais;
    private Color corCameraOriginal;
    private TextMeshProUGUI textoLegenda;
    private GameObject painelLegenda;
    private Coroutine rotinaLegenda;
    private bool energiaAplicada;
    private bool inicializado;

    private void Awake()
    {
        if (Atual != null && Atual != this) { Destroy(this); return; }
        Atual = this;
        if (puzzle == null) puzzle = FindFirstObjectByType<PuzzleEletrica>();

        ceuOriginal = RenderSettings.skybox;
        modoOriginal = RenderSettings.ambientMode;
        ambienteOriginal = RenderSettings.ambientLight;
        reflexoOriginal = RenderSettings.reflectionIntensity;
        cameraJogador = Camera.main;
        if (cameraJogador != null)
        {
            cameraFlagsOriginais = cameraJogador.clearFlags;
            corCameraOriginal = cameraJogador.backgroundColor;
            cameraJogador.clearFlags = CameraClearFlags.SolidColor;
            cameraJogador.backgroundColor = Color.black;
        }

        FirstPersonController jogador = FindFirstObjectByType<FirstPersonController>();
        DynamoFlashlight lanterna = FindFirstObjectByType<DynamoFlashlight>();
        Light luzLanterna = lanterna != null ? lanterna.spotlight : null;
        luzesOriginais = System.Array.FindAll(FindObjectsByType<Light>(FindObjectsSortMode.None),
            luz => luz != luzLanterna && (jogador == null || !luz.transform.IsChildOf(jogador.transform)));
        estadosOriginais = new bool[luzesOriginais.Length];
        for (int i = 0; i < luzesOriginais.Length; i++)
        {
            estadosOriginais[i] = luzesOriginais[i].enabled;
            luzesOriginais[i].enabled = false;
        }

        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.reflectionIntensity = 0f;
        CriarLegendas();
        CriarLuminarias();
        inicializado = true;
        if (puzzle != null && puzzle.CircuitoCompleto) AplicarEnergia(false);
    }

    private void Update()
    {
        if (!energiaAplicada && puzzle != null && puzzle.CircuitoCompleto)
            AplicarEnergia(true);
    }

    private void CriarLuminarias()
    {
        GameObject grupo = GameObject.Find("Containers");
        Bounds area = new Bounds(new Vector3(0f, 4f, 20f), new Vector3(45f, 8f, 75f));
        if (grupo != null)
        {
            Renderer[] renderizadores = grupo.GetComponentsInChildren<Renderer>(false);
            bool encontrou = false;
            foreach (Renderer renderizador in renderizadores)
            {
                if (!encontrou) { area = renderizador.bounds; encontrou = true; }
                else area.Encapsulate(renderizador.bounds);
            }
        }

        luminarias = new Light[5];
        for (int z = 0; z < 2; z++)
        for (int x = 0; x < 2; x++)
        {
            GameObject objeto = new GameObject($"Luminaria de carga {z * 2 + x + 1}");
            objeto.transform.SetParent(transform, false);
            float px = Mathf.Lerp(area.min.x, area.max.x, (x + 0.5f) / 2f);
            float pz = Mathf.Lerp(area.min.z, area.max.z, (z + 0.5f) / 2f);
            objeto.transform.position = new Vector3(px, area.max.y + 2f, pz);
            objeto.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Light luz = objeto.AddComponent<Light>();
            luz.type = LightType.Spot;
            luz.shadows = LightShadows.None;
            luz.spotAngle = 105f;
            luz.range = Mathf.Max(26f, area.size.z * 0.6f);
            luz.intensity = intensidadeLuminarias;
            luz.color = new Color(0.78f, 0.88f, 1f);
            luz.enabled = false;
            luminarias[z * 2 + x] = luz;
        }
        CriarLuzSala(4, "Luminaria da sala do diario", new Vector3(12f, 5f, 27f), 16f);
    }

    private void CriarLuzSala(int indice, string nome, Vector3 posicao, float alcance)
    {
        GameObject objeto = new GameObject(nome);
        objeto.transform.SetParent(transform, false);
        objeto.transform.position = posicao;
        Light luz = objeto.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.shadows = LightShadows.None;
        luz.range = alcance;
        luz.intensity = 0.9f;
        luz.color = new Color(0.78f, 0.88f, 1f);
        luz.enabled = false;
        luminarias[indice] = luz;
    }

    private void AplicarEnergia(bool anunciar)
    {
        energiaAplicada = true;
        RenderSettings.ambientLight = ambienteComEnergia;
        RenderSettings.reflectionIntensity = 0.35f;
        if (luminarias != null)
            foreach (Light luz in luminarias) if (luz != null) luz.enabled = true;

        if (anunciar && !EstadoMundo.EstaConcluido(chaveChamado))
        {
            EstadoMundo.MarcarConcluido(chaveChamado);
            StartCoroutine(ChamadoNoAltoFalante());
        }
    }

    private IEnumerator ChamadoNoAltoFalante()
    {
        yield return new WaitForSeconds(1.5f);
        string[] falas = {
            "Alô? Alô? Quem ligou a energia?",
            "Tem mais alguém nesse navio?",
            "Se tiver, por favor, me ajuda!",
            "Estou preso na sala em frente à elétrica.",
            "Por favor... se alguém estiver me escutando, me ajude!"
        };
        foreach (string fala in falas)
        {
            MostrarLegenda(fala, 3.6f);
            yield return new WaitForSeconds(3.9f);
        }
    }

    public void MostrarLegenda(string mensagem, float segundos = 3f)
    {
        if (textoLegenda == null) return;
        if (rotinaLegenda != null) StopCoroutine(rotinaLegenda);
        rotinaLegenda = StartCoroutine(ExibirLegenda(mensagem, segundos));
    }

    private IEnumerator ExibirLegenda(string mensagem, float segundos)
    {
        textoLegenda.text = mensagem;
        painelLegenda.SetActive(true);
        yield return new WaitForSecondsRealtime(segundos);
        painelLegenda.SetActive(false);
        rotinaLegenda = null;
    }

    private void CriarLegendas()
    {
        GameObject raiz = new GameObject("Legendas da carga", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        raiz.transform.SetParent(transform, false);
        Canvas canvas = raiz.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        CanvasScaler escala = raiz.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);

        painelLegenda = new GameObject("Fundo da legenda", typeof(RectTransform), typeof(Image));
        painelLegenda.transform.SetParent(raiz.transform, false);
        RectTransform painelRect = painelLegenda.GetComponent<RectTransform>();
        painelRect.anchorMin = painelRect.anchorMax = new Vector2(0.5f, 0f);
        painelRect.pivot = new Vector2(0.5f, 0f);
        painelRect.anchoredPosition = new Vector2(0f, 48f);
        painelRect.sizeDelta = new Vector2(1420f, 135f);
        painelLegenda.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.76f);

        GameObject texto = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        texto.transform.SetParent(painelLegenda.transform, false);
        RectTransform textoRect = texto.GetComponent<RectTransform>();
        textoRect.anchorMin = Vector2.zero;
        textoRect.anchorMax = Vector2.one;
        textoRect.offsetMin = new Vector2(28f, 10f);
        textoRect.offsetMax = new Vector2(-28f, -10f);
        textoLegenda = texto.GetComponent<TextMeshProUGUI>();
        textoLegenda.alignment = TextAlignmentOptions.Center;
        textoLegenda.fontSize = 33f;
        textoLegenda.color = Color.white;
        textoLegenda.raycastTarget = false;
        painelLegenda.SetActive(false);
    }

    private void OnDisable() => RestaurarCena();
    private void OnDestroy() => RestaurarCena();

    private void RestaurarCena()
    {
        if (!inicializado) return;
        RenderSettings.skybox = ceuOriginal;
        RenderSettings.ambientMode = modoOriginal;
        RenderSettings.ambientLight = ambienteOriginal;
        RenderSettings.reflectionIntensity = reflexoOriginal;
        if (cameraJogador != null)
        {
            cameraJogador.clearFlags = cameraFlagsOriginais;
            cameraJogador.backgroundColor = corCameraOriginal;
        }
        for (int i = 0; i < luzesOriginais.Length; i++)
            if (luzesOriginais[i] != null) luzesOriginais[i].enabled = estadosOriginais[i];
        if (Atual == this) Atual = null;
        inicializado = false;
    }
}
