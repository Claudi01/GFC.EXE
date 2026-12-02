using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MontarFluxoCarga
{
    private const string CenaAlvo = "Assets/Scenes/Parte 1/Aréa de Carga.unity";
    private const string RaizNome = "Fluxo_Carga_Cenario";

    [MenuItem("Tools/GFC/Fluxo/Montar terminais, queda e pistas")]
    private static void MontarTerminais()
    {
        if (!CenaCorreta()) return;
        Transform raiz = Raiz();
        if (raiz.Find("Escotilha_Central") != null)
        {
            Debug.Log("[GFC_CARGA] Terminais já montados.");
            return;
        }
        PuzzleEletrica puzzle = UnityEngine.Object.FindFirstObjectByType<PuzzleEletrica>();
        GameObject grupoContainers = GameObject.Find("Containers");
        if (puzzle == null || grupoContainers == null)
        {
            Debug.LogError("[GFC_CARGA] Puzzle ou grupo Containers ausente.");
            return;
        }

        Material metal = MaterialCena("MetalEscuro", new Color(0.12f, 0.15f, 0.18f));
        Material tampaMaterial = MaterialCena("TampaEscotilha", new Color(0.21f, 0.25f, 0.28f));
        Material verde = MaterialCena("TerminalAtivo", new Color(0.10f, 0.50f, 0.35f));
        Material vermelho = MaterialCena("TerminalAvariado", new Color(0.48f, 0.11f, 0.10f));
        Material papel = MaterialCena("PapelEnvelhecido", new Color(0.72f, 0.66f, 0.50f));

        GameObject escotilha = new GameObject("Escotilha_Central");
        escotilha.transform.SetParent(raiz, false);
        GameObject tampa = Bloco("Tampa móvel", new Vector3(-10f, 0.66f, 0f),
            new Vector3(18.5f, 0.22f, 19.4f), tampaMaterial, escotilha.transform);
        Bloco("Trilho oeste", new Vector3(-19.35f, 0.9f, 0f), new Vector3(0.25f, 0.3f, 19.6f), metal, escotilha.transform);
        Bloco("Trilho leste", new Vector3(-0.65f, 0.9f, 0f), new Vector3(0.25f, 0.3f, 19.6f), metal, escotilha.transform);

        List<GameObject> superiores = grupoContainers.transform.Cast<Transform>()
            .Where(t => t.position.x > -19.3f && t.position.x < -0.7f &&
                t.position.z > -9.7f && t.position.z < 9.7f && t.position.y > 0f)
            .Select(t => t.gameObject).ToList();
        GameObject[] plataformas = new GameObject[3];
        for (int i = 0; i < plataformas.Length; i++)
        {
            float z = -6f + i * 6f;
            GameObject grupo = new GameObject("Container caído - travessia " + (i + 1));
            grupo.transform.SetParent(escotilha.transform, false);
            Bloco("Base", new Vector3(-10f, -3.05f, z), new Vector3(5.5f, 2.4f, 2.5f), metal, grupo.transform);
            Bloco("Superior", new Vector3(-10f, -0.65f, z), new Vector3(5.5f, 2.4f, 2.5f), metal, grupo.transform);
            grupo.SetActive(false);
            plataformas[i] = grupo;
        }

        TerminalEscotilhaCarga intacto = Terminal("Terminal_Escotilha_Central", new Vector3(-2.3f, 0.75f, -12.6f),
            metal, verde, raiz, false);
        Atribuir(intacto, "puzzle", puzzle);
        Atribuir(intacto, "tampa", tampa);
        AtribuirArray(intacto, "containersSobreEscotilha", superiores.ToArray());
        AtribuirArray(intacto, "plataformasNoPoco", plataformas);
        Atribuir(intacto, "somDaQueda", AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/Sons/Carga/Queda_Containers_Carga.wav"));

        TerminalEscotilhaCarga avariado = Terminal("Terminal_Poco_Entrada_Avariado", new Vector3(12f, 0.75f, -12.6f),
            metal, vermelho, raiz, true);
        Atribuir(avariado, "puzzle", puzzle);

        GameObject peDeCabra = Buscar("Pickup_PeDeCabra");
        if (peDeCabra != null)
        {
            Undo.RecordObject(peDeCabra.transform, "Mover pé de cabra para o labirinto");
            peDeCabra.transform.position = new Vector3(5.1f, -3.35f, -7.45f);
            EditorUtility.SetDirty(peDeCabra.transform);
        }

        Documento("Registro_Manutencao_01", new Vector3(17f, -4.12f, 3.6f),
            "Registro de manutenção", "Terminal de entrada avariado. O terminal da escotilha central só responde depois que o circuito da elétrica for reparado.",
            papel, raiz);
        Documento("Registro_Carga_02", new Vector3(7.1f, -4.12f, -7.4f),
            "Lista de carga", "Uma ferramenta de alavanca foi deixada no contêiner aberto. A porta da elétrica continua emperrada.",
            papel, raiz);

        Salvar();
        Debug.Log("[GFC_CARGA] Escotilha e dois terminais montados. Containers superiores selecionados: " + superiores.Count +
            ". Pé de cabra movido para o contêiner aberto.");
    }

    [MenuItem("Tools/GFC/Fluxo/Montar janela e sala do diario")]
    private static void MontarSala()
    {
        if (!CenaCorreta()) return;
        Transform raiz = Raiz();
        if (raiz.Find("Janela_Eletrica") != null)
        {
            Debug.Log("[GFC_CARGA] Janela e sala já montadas.");
            return;
        }
        GameObject paredeEletrica = Buscar("Parede 1", "Eletrica Terreno");
        GameObject paredeResgate = Buscar("Parede 1 (1)", "Sala sem nome terreno");
        if (paredeEletrica == null || paredeResgate == null)
        {
            Debug.LogError("[GFC_CARGA] Paredes das duas salas não encontradas.");
            return;
        }
        Material parede1 = paredeEletrica.GetComponent<Renderer>().sharedMaterial;
        Material parede2 = paredeResgate.GetComponent<Renderer>().sharedMaterial;
        Material metal = MaterialCena("MetalEscuro", new Color(0.12f, 0.15f, 0.18f));
        Material corpo = MaterialCena("RoupaCorpo", new Color(0.15f, 0.18f, 0.20f));
        Material pele = MaterialCena("PeleApagada", new Color(0.42f, 0.37f, 0.32f));
        Material livro = MaterialCena("DiarioEscuro", new Color(0.17f, 0.11f, 0.09f));
        Material papel = MaterialCena("PapelEnvelhecido", new Color(0.72f, 0.66f, 0.50f));

        GameObject janela = new GameObject("Janela_Eletrica");
        janela.transform.SetParent(raiz, false);
        DesligarParedeOriginal(paredeEletrica);
        // Mesmas dimensões da parede existente; preserva a abertura da porta no pavimento inferior.
        Parede("Esquerda inferior", 2.08f, 5.08f, 0f, 7.5f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Direita inferior", 6.64f, 22.4f, 0f, 7.5f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Soleira porta", 5.08f, 6.64f, 0f, 0.72f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Verga porta", 5.08f, 6.64f, 3.88f, 7.5f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Lado esquerdo janela", 2.08f, 8f, 7.5f, 13.42f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Lado direito janela", 20f, 22.4f, 7.5f, 13.42f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Peitoril janela", 8f, 20f, 7.5f, 8.2f, -16.49f, 0.76f, parede1, janela.transform);
        Parede("Topo janela", 8f, 20f, 12.4f, 13.42f, -16.49f, 0.76f, parede1, janela.transform);
        Bloco("Montante central", new Vector3(14f, 10.3f, -16.49f), new Vector3(0.15f, 4.2f, 0.83f), metal, janela.transform);
        Bloco("Alto-falante", new Vector3(19.9f, 10.8f, -17.12f), new Vector3(0.8f, 0.6f, 0.22f), metal, janela.transform);

        GameObject sala = new GameObject("Sala_do_Diario");
        sala.transform.SetParent(raiz, false);
        DesligarParedeOriginal(paredeResgate);
        Parede("Parede esquerda", 2.08f, 5.35f, 0f, 13.42f, 15.72f, 0.34f, parede2, sala.transform);
        Parede("Parede direita", 7.65f, 22.4f, 0f, 13.42f, 15.72f, 0.34f, parede2, sala.transform);
        Parede("Soleira", 5.35f, 7.65f, 0f, 0.75f, 15.72f, 0.34f, parede2, sala.transform);
        Parede("Verga", 5.35f, 7.65f, 4f, 13.42f, 15.72f, 0.34f, parede2, sala.transform);

        GameObject porta = new GameObject("Porta_Sala_Resgate");
        porta.transform.SetParent(sala.transform, false);
        porta.transform.position = new Vector3(5.38f, 0.75f, 15.72f);
        Bloco("Folha", new Vector3(6.48f, 2.37f, 15.72f), new Vector3(2.15f, 3.25f, 0.17f), metal, porta.transform);
        PortaSalaCarga comportamento = porta.AddComponent<PortaSalaCarga>();
        Atribuir(comportamento, "puzzle", UnityEngine.Object.FindFirstObjectByType<PuzzleEletrica>());

        GameObject morto = new GameObject("Corpo_na_sala");
        morto.transform.SetParent(sala.transform, false);
        Bloco("Torso", new Vector3(13.2f, 1.12f, 28f), new Vector3(1.35f, 0.45f, 0.7f), corpo, morto.transform);
        GameObject cabeca = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cabeca.name = "Cabeça";
        cabeca.transform.SetParent(morto.transform, false);
        cabeca.transform.position = new Vector3(14.15f, 1.05f, 28f);
        cabeca.transform.localScale = new Vector3(0.43f, 0.43f, 0.43f);
        cabeca.GetComponent<Renderer>().sharedMaterial = pele;
        Bloco("Perna esquerda", new Vector3(12.25f, 1.02f, 27.72f), new Vector3(1.2f, 0.28f, 0.24f), corpo, morto.transform);
        Bloco("Perna direita", new Vector3(12.25f, 1.02f, 28.28f), new Vector3(1.2f, 0.28f, 0.24f), corpo, morto.transform);
        GameObject arma = new GameObject("Arma_ao_lado_do_corpo");
        arma.transform.SetParent(sala.transform, false);
        Bloco("Cano", new Vector3(14.9f, 0.87f, 27f), new Vector3(0.58f, 0.10f, 0.15f), metal, arma.transform);
        Bloco("Cabo", new Vector3(14.63f, 0.77f, 27.1f), new Vector3(0.15f, 0.25f, 0.18f), metal, arma.transform);

        GameObject diario = new GameObject("Diario_do_Passado");
        diario.transform.SetParent(sala.transform, false);
        Bloco("Capa", new Vector3(11.85f, 0.83f, 28.75f), new Vector3(0.52f, 0.13f, 0.72f), livro, diario.transform);
        Bloco("Folhas", new Vector3(11.85f, 0.91f, 28.75f), new Vector3(0.43f, 0.025f, 0.63f), papel, diario.transform, false);
        diario.AddComponent<DiarioPassadoCarga>();
        Documento("Bilhete_ao_lado_do_corpo", new Vector3(12.8f, 0.82f, 29.7f),
            "Bilhete amassado", "Se alguém encontrou este diário, precisa saber o que aconteceu antes de a energia acabar.", papel, sala.transform);

        Salvar();
        Debug.Log("[GFC_CARGA] Janela panorâmica e sala de resgate montadas. A cena do passado ainda não existe.");
    }

    private static bool CenaCorreta()
    {
        if (SceneManager.GetActiveScene().path == CenaAlvo) return true;
        EditorUtility.DisplayDialog("Cena incorreta", "Abra Aréa de Carga.", "OK");
        return false;
    }

    private static Transform Raiz()
    {
        GameObject raiz = Buscar(RaizNome);
        if (raiz == null)
        {
            raiz = new GameObject(RaizNome);
            Undo.RegisterCreatedObjectUndo(raiz, "Montar fluxo da carga");
        }
        return raiz.transform;
    }

    private static GameObject Buscar(string nome, string pai = null)
    {
        Scene cena = SceneManager.GetActiveScene();
        return Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(go => go.scene == cena && go.name == nome &&
            (pai == null || (go.transform.parent != null && go.transform.parent.name == pai)));
    }

    private static Material MaterialCena(string nome, Color cor)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder("Assets/Materials/Carga")) AssetDatabase.CreateFolder("Assets/Materials", "Carga");
        string caminho = "Assets/Materials/Carga/" + nome + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(caminho);
        if (material != null) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        material = new Material(shader) { name = nome, color = cor };
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", cor);
        AssetDatabase.CreateAsset(material, caminho);
        return material;
    }

    private static GameObject Bloco(string nome, Vector3 posicao, Vector3 tamanho, Material material,
        Transform pai, bool colisor = true)
    {
        GameObject bloco = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bloco.name = nome;
        bloco.transform.SetParent(pai, true);
        bloco.transform.position = posicao;
        bloco.transform.localScale = tamanho;
        bloco.GetComponent<Renderer>().sharedMaterial = material;
        if (!colisor) bloco.GetComponent<Collider>().enabled = false;
        return bloco;
    }

    private static TerminalEscotilhaCarga Terminal(string nome, Vector3 posicao, Material metal,
        Material tela, Transform pai, bool avariado)
    {
        GameObject raiz = new GameObject(nome);
        raiz.transform.SetParent(pai, false);
        raiz.transform.position = posicao;
        Bloco("Pedestal", posicao + new Vector3(0f, 0.52f, 0f), new Vector3(0.8f, 1.04f, 0.65f), metal, raiz.transform);
        Bloco("Painel", posicao + new Vector3(0f, 1.15f, -0.10f), new Vector3(1.05f, 0.45f, 0.55f), metal, raiz.transform);
        Bloco("Tela", posicao + new Vector3(0f, 1.17f, -0.39f), new Vector3(0.74f, 0.26f, 0.025f), tela, raiz.transform);
        TerminalEscotilhaCarga componente = raiz.AddComponent<TerminalEscotilhaCarga>();
        if (avariado)
        {
            SerializedObject so = new SerializedObject(componente);
            so.FindProperty("avariado").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        return componente;
    }

    private static void Documento(string nome, Vector3 posicao, string titulo, string texto, Material papel, Transform pai)
    {
        GameObject raiz = new GameObject(nome);
        raiz.transform.SetParent(pai, false);
        Bloco("Folha", posicao, new Vector3(0.52f, 0.04f, 0.7f), papel, raiz.transform);
        DocumentoCarga documento = raiz.AddComponent<DocumentoCarga>();
        documento.Configurar(titulo, texto);
    }

    private static void Parede(string nome, float xmin, float xmax, float ymin, float ymax,
        float z, float espessura, Material material, Transform pai)
    {
        Bloco(nome, new Vector3((xmin + xmax) * 0.5f, (ymin + ymax) * 0.5f, z),
            new Vector3(xmax - xmin, ymax - ymin, espessura), material, pai);
    }

    private static void DesligarParedeOriginal(GameObject parede)
    {
        foreach (Renderer r in parede.GetComponents<Renderer>())
        {
            Undo.RecordObject(r, "Abrir parede");
            r.enabled = false;
        }
        foreach (Collider c in parede.GetComponents<Collider>())
        {
            Undo.RecordObject(c, "Abrir parede");
            c.enabled = false;
        }
    }

    private static void Atribuir(Component componente, string campo, UnityEngine.Object referencia)
    {
        SerializedObject so = new SerializedObject(componente);
        so.FindProperty(campo).objectReferenceValue = referencia;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AtribuirArray(Component componente, string campo, GameObject[] objetos)
    {
        SerializedObject so = new SerializedObject(componente);
        SerializedProperty lista = so.FindProperty(campo);
        lista.arraySize = objetos.Length;
        for (int i = 0; i < objetos.Length; i++) lista.GetArrayElementAtIndex(i).objectReferenceValue = objetos[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Salvar()
    {
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        SceneView.RepaintAll();
    }
}
