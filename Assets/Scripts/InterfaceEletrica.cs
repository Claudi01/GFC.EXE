using UnityEngine;
using UnityEngine.UI;

/// <summary>Elementos graficos compartilhados pelo manual e pela interface de reparo.</summary>
internal static class InterfaceEletrica
{
    internal static readonly Color Fundo = new Color32(18, 23, 25, 255);
    internal static readonly Color Cartao = new Color32(32, 40, 42, 255);
    internal static readonly Color Borda = new Color32(83, 99, 96, 255);
    internal static readonly Color TextoClaro = new Color32(239, 233, 210, 255);
    internal static readonly Color Suave = new Color32(174, 189, 182, 255);
    internal static readonly Color Cobre = new Color32(238, 167, 94, 255);
    internal static readonly Color Verde = new Color32(118, 220, 160, 255);

    internal static Image Bloco(Transform pai, float x, float y, float w, float h, Color cor)
    {
        Image imagem = new GameObject("Forma", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Posicionar(imagem.rectTransform, pai, x, y, w, h);
        imagem.color = cor;
        imagem.raycastTarget = false;
        return imagem;
    }

    internal static Text Texto(Transform pai, string valor, float x, float y, float w, float h,
        int tamanho, Color cor, TextAnchor alinhamento = TextAnchor.MiddleLeft)
    {
        Text texto = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        Posicionar(texto.rectTransform, pai, x, y, w, h);
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = tamanho;
        texto.alignment = alinhamento;
        texto.color = cor;
        texto.text = valor;
        texto.raycastTarget = false;
        return texto;
    }

    internal static void Posicionar(RectTransform rect, Transform pai, float x, float y, float w, float h)
    {
        rect.SetParent(pai, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }

    internal static void IlustrarDefeito(Transform pai, TipoDefeitoEletrico defeito, DesafioReparoEletrico desafio,
        bool mostrarSolucao = false)
    {
        switch (defeito)
        {
            case TipoDefeitoEletrico.FioRompido:
                DesenharPonta(pai, -105, 1);
                DesenharPonta(pai, 105, -1);
                if (mostrarSolucao) DesenharFaixaFio(pai, -55);
                break;
            case TipoDefeitoEletrico.AlavancaDesalinhada:
                DesenharAlavanca(pai, desafio.PosicaoAlavanca);
                break;
            case TipoDefeitoEletrico.LigacaoIndevida:
                for (int cabo = 0; cabo < 3; cabo++)
                {
                    Image linha = DesenharCabo(pai, 48 - 48 * cabo, desafio.Terminal(cabo, 0), desafio.Terminal(cabo, 1));
                    if (mostrarSolucao && desafio.CaboCorreto(cabo)) linha.color = Verde;
                }
                break;
        }
    }

    internal static RectTransform DesenharPonta(Transform pai, float x, int lado)
    {
        RectTransform ponta = Bloco(pai, x, 0, 97, 12, Borda).rectTransform;
        Bloco(ponta, lado * 32, 0, 33, 8, Cobre);
        return ponta;
    }

    internal static void DesenharFaixaFio(Transform pai, float y)
    {
        Bloco(pai, 0, y, 300, 16, Borda);
        float faixa = (DesafioReparoEletrico.FimFaixaFio - DesafioReparoEletrico.InicioFaixaFio) * 300;
        float inicio = -150 + DesafioReparoEletrico.InicioFaixaFio * 300;
        Bloco(pai, inicio + faixa / 2, y, faixa, 22, Verde);
    }

    internal static RectTransform DesenharAlavanca(Transform pai, float posicao)
    {
        Bloco(pai, 0, 36, 32, 100, Borda);
        Bloco(pai, -27, 59, 12, 5, Verde);
        Bloco(pai, 27, 59, 12, 5, Verde);
        RectTransform braco = Bloco(pai, 0, -30, 0, 0, Color.clear).rectTransform;
        Bloco(braco, 0, 44, 16, 94, Cobre);
        Bloco(braco, 0, 89, 38, 16, TextoClaro);
        Bloco(braco, 0, 89, 21, 5, Fundo);
        Bloco(pai, 0, -30, 27, 27, Suave);
        braco.localRotation = Quaternion.Euler(0, 0, -posicao * 52f);
        return braco;
    }

    internal static Image DesenharCabo(Transform pai, float y, string esquerdo, string direito)
    {
        Image linha = Bloco(pai, 0, y, 138, 8, Borda);
        Bloco(pai, -88, y, 37, 33, Fundo);
        Bloco(pai, 88, y, 37, 33, Fundo);
        Texto(pai, esquerdo, -88, y, 35, 32, 19, TextoClaro, TextAnchor.MiddleCenter);
        Texto(pai, direito, 88, y, 35, 32, 19, TextoClaro, TextAnchor.MiddleCenter);
        return linha;
    }
}
