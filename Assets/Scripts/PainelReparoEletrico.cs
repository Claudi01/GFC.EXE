using UnityEngine;
using UnityEngine.UI;
using static InterfaceEletrica;

/// <summary>Controla a leitura do manual, a escolha da ferramenta e o reparo em primeira pessoa.</summary>
public sealed class PainelReparoEletrico : MonoBehaviour
{
    private enum Tela { Fechada, Manual, Inspecao, Reparo }

    private Tela tela;
    private GameObject canvas;
    private RectTransform pagina;
    private CaixaEnergia caixa;
    private TipoDefeitoEletrico defeito;
    private DesafioReparoEletrico desafio;
    private ItemDefinition[] ferramentas;
    private ItemDefinition ferramentaEscolhida;
    private GameplayState gameplay;
    private Text aviso;
    private Image[] opcoes;
    private Image[] cabos;
    private RectTransform pontaEsquerda, pontaDireita, barraFio, alavanca;
    private int selecao;
    private bool segurandoFio;
    private bool aguardarTeclaSoltar;

    internal void AbrirManual()
    {
        if (!Abrir(Tela.Manual)) return;
        NovaPagina("Manual de manutenção", "SALA ELÉTRICA", "ESC  Fechar");
        CriarCartaoManual(-260, "Fio rompido", "Fio de cobre", "Segure E e solte quando o\nmarcador entrar na faixa.", TipoDefeitoEletrico.FioRompido);
        CriarCartaoManual(0, "Alavanca desalinhada", "Chave de fenda", "A e D movem a alavanca.\nAlinhe as marcas e confirme com E.", TipoDefeitoEletrico.AlavancaDesalinhada);
        CriarCartaoManual(260, "Ligação indevida", "Alicate de corte", $"Use A e D para escolher o cabo\n{DesafioReparoEletrico.TerminalA}–{DesafioReparoEletrico.TerminalB}. Pressione E para cortar.", TipoDefeitoEletrico.LigacaoIndevida);
        Texto(pagina, "CONSOLE    →    ENERGIZADO    →    FALHA    ···    SEM ALIMENTAÇÃO", 0, -159, 760, 30, 18, Verde, TextAnchor.MiddleCenter);
    }

    internal void AbrirReparo(CaixaEnergia armario)
    {
        TipoDefeitoEletrico tipo = armario.puzzle.ObterDefeito(armario);
        if (tipo == TipoDefeitoEletrico.Nenhum || !Abrir(Tela.Inspecao)) return;

        caixa = armario;
        defeito = tipo;
        desafio = new DesafioReparoEletrico(Random.Range(0, 3), Random.value < 0.5f);
        ferramentas = new[] { armario.puzzle.fioCobre, armario.puzzle.chaveFenda, armario.puzzle.alicate };
        selecao = 0;
        NovaPagina("Armário " + caixa.idCaixa, "INSPEÇÃO", "A / D  Escolher ferramenta       E  Usar       ESC  Sair");
        IlustrarDefeito(Diagrama(0, 38, 0.95f), defeito, desafio);
        opcoes = new Image[ferramentas.Length];
        for (int i = 0; i < ferramentas.Length; i++)
        {
            float x = (i - 1) * 235;
            opcoes[i] = Bloco(pagina, x, -114, 219, 59, Cartao);
            Texto(pagina, ferramentas[i].nome, x, -105, 205, 24, 20, TextoClaro, TextAnchor.MiddleCenter);
            Texto(pagina, Possui(ferramentas[i]) ? "Na maleta" : "Indisponível", x, -129, 205, 21, 16, Suave, TextAnchor.MiddleCenter);
        }
        AtualizarSelecao(opcoes);
    }

    private bool Abrir(Tela destino)
    {
        if (!isActiveAndEnabled || tela != Tela.Fechada) return false;
        gameplay = GameplayState.Instancia;
        if (gameplay != null && gameplay.EstaBloqueado) return false;
        gameplay?.Bloquear(GameplayBlockReason.PainelEletrica);
        tela = destino;
        aguardarTeclaSoltar = true;
        return true;
    }

    private void Update()
    {
        if (tela == Tela.Fechada) return;
        if (Input.GetKeyDown(KeyCode.Escape) ||
            (gameplay != null && (!gameplay.EstaBloqueadoPor(GameplayBlockReason.PainelEletrica) ||
                !gameplay.PodeAssumirControle(GameplayBlockReason.PainelEletrica))) ||
            (tela != Tela.Manual && (caixa == null || !caixa.isActiveAndEnabled)))
        {
            Fechar();
            return;
        }
        if (tela == Tela.Manual) return;
        if (aguardarTeclaSoltar)
        {
            if (!Input.GetKey(KeyCode.E)) aguardarTeclaSoltar = false;
            return;
        }

        if (tela == Tela.Inspecao)
        {
            MoverSelecao(opcoes);
            if (Input.GetKeyDown(KeyCode.E)) ConfirmarFerramenta();
            return;
        }

        switch (defeito)
        {
            case TipoDefeitoEletrico.FioRompido:
                AtualizarFio();
                break;
            case TipoDefeitoEletrico.AlavancaDesalinhada:
                int direcao = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
                desafio.AjustarAlavanca(direcao, Time.unscaledDeltaTime);
                alavanca.localRotation = Quaternion.Euler(0, 0, -desafio.PosicaoAlavanca * 52f);
                if (Input.GetKeyDown(KeyCode.E)) Avaliar(desafio.AlavancaAlinhada, "As marcas ainda estão fora de alinhamento.");
                break;
            case TipoDefeitoEletrico.LigacaoIndevida:
                MoverSelecao(cabos);
                if (Input.GetKeyDown(KeyCode.E)) Avaliar(desafio.CaboCorreto(selecao), "Esse cabo pertence ao circuito. Tente outro.");
                break;
        }
    }

    private static bool Possui(ItemDefinition item)
    {
        return item != null && SistemaInventario.Instancia != null && SistemaInventario.Instancia.Possui(item.id);
    }

    private void ConfirmarFerramenta()
    {
        ItemDefinition item = ferramentas[selecao];
        if (!Possui(item))
        {
            aviso.text = "Esse item ainda não está na sua maleta.";
            return;
        }
        if (item != caixa.puzzle.ObterItemReparo(caixa))
        {
            aviso.text = "Essa ferramenta não serve para este reparo.";
            return;
        }
        ferramentaEscolhida = item;
        tela = Tela.Reparo;
        aguardarTeclaSoltar = true;
        selecao = 0;

        switch (defeito)
        {
            case TipoDefeitoEletrico.FioRompido:
                NovaPagina("Reconectar o fio", item.nome, "E  Segurar e soltar na faixa       ESC  Sair");
                PrepararFio();
                break;
            case TipoDefeitoEletrico.AlavancaDesalinhada:
                NovaPagina("Alinhar a alavanca", item.nome, "A / D  Ajustar       E  Confirmar       ESC  Sair");
                alavanca = DesenharAlavanca(Diagrama(0, 35, 1.5f), desafio.PosicaoAlavanca);
                break;
            case TipoDefeitoEletrico.LigacaoIndevida:
                NovaPagina("Remover a ligação indevida", item.nome, "A / D  Selecionar cabo       E  Cortar       ESC  Sair");
                RectTransform desenho = Diagrama(0, 29, 1.2f);
                cabos = new Image[3];
                for (int i = 0; i < cabos.Length; i++)
                    cabos[i] = DesenharCabo(desenho, 47 - 47 * i, desafio.Terminal(i, 0), desafio.Terminal(i, 1));
                AtualizarSelecao(cabos);
                break;
        }
    }

    private void PrepararFio()
    {
        RectTransform desenho = Diagrama(0, 64, 1.2f);
        pontaEsquerda = DesenharPonta(desenho, -105, 1);
        pontaDireita = DesenharPonta(desenho, 105, -1);
        DesenharFaixaFio(desenho, -70);
        barraFio = Bloco(desenho, -150, -70, 6, 34, TextoClaro).rectTransform;
        desafio.ReiniciarFio();
        DesenharProgressoFio();
    }

    private void AtualizarFio()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            segurandoFio = true;
            aviso.text = string.Empty;
        }
        if (!segurandoFio) return;

        if (Input.GetKey(KeyCode.E))
        {
            desafio.AvancarFio(Time.unscaledDeltaTime);
            DesenharProgressoFio();
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            segurandoFio = false;
            Avaliar(desafio.FioNaFaixa, "O marcador saiu da faixa. Segure E para tentar de novo.");
            if (tela != Tela.Reparo) return;
            desafio.ReiniciarFio();
            DesenharProgressoFio();
        }
    }

    private void DesenharProgressoFio()
    {
        float progresso = desafio.ProgressoFio;
        float distancia = Mathf.Lerp(105, 49, progresso);
        pontaEsquerda.anchoredPosition = new Vector2(-distancia, 0);
        pontaDireita.anchoredPosition = new Vector2(distancia, 0);
        barraFio.anchoredPosition = new Vector2(-150 + 300 * progresso, -70);
    }

    private void Avaliar(bool acertou, string erro)
    {
        if (!acertou)
        {
            aviso.text = erro;
            return;
        }
        if (caixa.puzzle.TentarConcluirReparo(caixa, ferramentaEscolhida))
        {
            Fechar();
            return;
        }
        aviso.text = "Não foi possível concluir. Confira o item na maleta ou saia para tentar de novo.";
    }

    private void MoverSelecao(Image[] entradas)
    {
        int passo = (Input.GetKeyDown(KeyCode.D) ? 1 : 0) - (Input.GetKeyDown(KeyCode.A) ? 1 : 0);
        if (passo == 0) return;
        selecao = (selecao + passo + entradas.Length) % entradas.Length;
        AtualizarSelecao(entradas);
        aviso.text = string.Empty;
    }

    private void AtualizarSelecao(Image[] entradas)
    {
        for (int i = 0; i < entradas.Length; i++)
            entradas[i].color = i == selecao ? (tela == Tela.Inspecao ? Borda : Verde) : (tela == Tela.Inspecao ? Cartao : Borda);
    }

    private void NovaPagina(string titulo, string contexto, string controles)
    {
        if (canvas == null)
        {
            canvas = new GameObject("Interface da elétrica", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            Canvas camada = canvas.GetComponent<Canvas>();
            camada.renderMode = RenderMode.ScreenSpaceOverlay;
            camada.sortingOrder = 50;
            CanvasScaler escala = canvas.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(960, 540);
            escala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            RectTransform sombra = Bloco(canvas.transform, 0, 0, 0, 0, new Color(0, 0, 0, 0.76f)).rectTransform;
            sombra.anchorMin = Vector2.zero;
            sombra.anchorMax = Vector2.one;
        }

        if (pagina != null)
        {
            pagina.gameObject.SetActive(false);
            Destroy(pagina.gameObject);
        }
        canvas.SetActive(true);
        pagina = Bloco(canvas.transform, 0, 0, 836, 474, Fundo).rectTransform;
        Bloco(pagina, 0, 234, 836, 5, Verde);
        Texto(pagina, contexto, 0, 196, 776, 26, 17, Verde);
        Texto(pagina, titulo, 0, 160, 776, 46, 35, TextoClaro);
        aviso = Texto(pagina, "", 0, -173, 770, 33, 18, Cobre, TextAnchor.MiddleCenter);
        Bloco(pagina, 0, -198, 776, 1, Borda);
        Texto(pagina, controles, 0, -216, 776, 24, 16, Suave, TextAnchor.MiddleCenter);
    }

    private RectTransform Diagrama(float x, float y, float escala)
    {
        RectTransform desenho = Bloco(pagina, x, y, 0, 0, Color.clear).rectTransform;
        desenho.localScale = Vector3.one * escala;
        return desenho;
    }

    private void CriarCartaoManual(float x, string titulo, string ferramenta, string instrucao, TipoDefeitoEletrico tipo)
    {
        RectTransform cartao = Bloco(pagina, x, -7, 244, 252, Cartao).rectTransform;
        Texto(cartao, titulo, 0, 96, 220, 27, 20, TextoClaro, TextAnchor.MiddleCenter);
        Texto(cartao, ferramenta, 0, 71, 220, 23, 17, Cobre, TextAnchor.MiddleCenter);
        RectTransform desenho = Bloco(cartao, 0, 2, 0, 0, Color.clear).rectTransform;
        desenho.localScale = Vector3.one * 0.67f;
        IlustrarDefeito(desenho, tipo, new DesafioReparoEletrico(0, true), mostrarSolucao: true);
        Texto(cartao, instrucao, 0, -81, 223, 62, 16, Suave, TextAnchor.MiddleCenter);
    }

    private void Fechar()
    {
        if (tela == Tela.Fechada) return;
        tela = Tela.Fechada;
        caixa = null;
        segurandoFio = false;
        if (canvas != null) canvas.SetActive(false);
        if (gameplay != null) gameplay.Liberar(GameplayBlockReason.PainelEletrica);
        gameplay = null;
    }

    private void OnDisable() => Fechar();

    private void OnDestroy()
    {
        if (canvas != null) Destroy(canvas);
    }

    private void OnApplicationFocus(bool foco)
    {
        if (!foco && segurandoFio)
        {
            segurandoFio = false;
            desafio.ReiniciarFio();
            DesenharProgressoFio();
        }
    }
}
