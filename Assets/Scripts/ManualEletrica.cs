using UnityEngine;
using UnityEngine.UI;
using static InterfaceEletrica;

/// <summary>Manual sobre o console, aberto pela mesma interação dos objetos da cena.</summary>
[ExecuteAlways]
[RequireComponent(typeof(BoxCollider))]
public sealed class ManualEletrica : InteragivelCenario
{
    [SerializeField] private PainelReparoEletrico painel;
    private GameObject capa;

    private void OnEnable()
    {
        if (capa != null || !gameObject.scene.IsValid()) return;

        capa = new GameObject("Capa do manual", typeof(RectTransform), typeof(Canvas));
        capa.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
        Canvas canvas = capa.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1;
        Posicionar((RectTransform)capa.transform, transform, 0, 0, 240, 156);
        capa.transform.localPosition += Vector3.back * 8f;

        Bloco(capa.transform, 0, 0, 240, 156, new Color32(229, 216, 174, 255));
        Bloco(capa.transform, -108, 0, 24, 156, new Color32(51, 97, 80, 255));
        Bloco(capa.transform, 11, -30, 175, 5, new Color32(51, 97, 80, 255));
        Texto(capa.transform, "MANUAL", 11, 28, 185, 56, 33, Fundo, TextAnchor.MiddleCenter);
        Texto(capa.transform, "SALA ELÉTRICA", 11, -10, 185, 32, 21, Fundo, TextAnchor.MiddleCenter);

        if (Application.IsPlaying(gameObject))
        {
            var central = GetComponentInParent<CentralEnergia>();
            AtualizarCapa(central != null && central.puzzle != null && central.puzzle.EnergiaLigada);
        }
    }

    internal void AtualizarCapa(bool ligada)
    {
        if (capa != null) capa.SetActive(ligada);
    }

    private void OnDisable()
    {
        if (capa == null) return;
        if (Application.IsPlaying(gameObject)) Destroy(capa);
        else DestroyImmediate(capa);
        capa = null;
    }

    public override string ObterTextoInteracao() => "[E] Ler manual de manutenção";

    public override void Interagir()
    {
        if (Application.IsPlaying(gameObject) && PodeInteragir && painel != null) painel.AbrirManual();
    }
}
