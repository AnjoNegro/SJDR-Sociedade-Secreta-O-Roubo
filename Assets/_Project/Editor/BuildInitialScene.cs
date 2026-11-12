
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildInitialScene
{
    private static Transform root;

    [MenuItem("SJDR/Criar Cena Inicial")]
    public static void Create()
    {
        SceneAssetCheck();

        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        root = new GameObject("CENARIO_SJDR").transform;

        Material stone = CreateMaterial("Calcamento", new Color(0.38f, 0.34f, 0.29f));
        Material lightStone = CreateMaterial("Pedra Clara", new Color(0.58f, 0.53f, 0.44f));
        Material facade = CreateMaterial("Fachadas Historicas", new Color(0.72f, 0.62f, 0.48f));
        Material roof = CreateMaterial("Telhados", new Color(0.30f, 0.16f, 0.12f));
        Material wood = CreateMaterial("Madeira", new Color(0.25f, 0.14f, 0.08f));
        Material green = CreateMaterial("Vegetacao", new Color(0.13f, 0.30f, 0.15f));
        Material gold = CreateMaterial("Pista Dourada", new Color(0.95f, 0.62f, 0.12f));
        Material dark = CreateMaterial("Detalhes Escuros", new Color(0.12f, 0.12f, 0.13f));

        // Calcamento
        CreateCube("Piso da Praca", new Vector3(0, -0.25f, 0),
            new Vector3(60, 0.5f, 46), stone);

        for (int x = -27; x <= 27; x += 3)
            CreateCube("Junta do Calcamento", new Vector3(x, 0.02f, 0),
                new Vector3(0.06f, 0.025f, 45), lightStone);

        for (int z = -21; z <= 21; z += 3)
            CreateCube("Junta do Calcamento", new Vector3(0, 0.02f, z),
                new Vector3(59, 0.025f, 0.06f), lightStone);

        // Fachadas
        CreateBuilding("Fachada Norte", new Vector3(0, 0, 25),
            new Vector3(60, 12, 5), facade, roof);

        CreateBuilding("Fachada Sul", new Vector3(0, 0, -25),
            new Vector3(60, 10, 5), facade, roof);

        CreateBuilding("Fachada Leste", new Vector3(32, 0, 0),
            new Vector3(5, 11, 50), facade, roof);

        CreateBuilding("Fachada Oeste", new Vector3(-32, 0, 0),
            new Vector3(5, 11, 50), facade, roof);

        // Portas e janelas
        for (int x = -24; x <= 24; x += 8)
        {
            CreateCube("Porta", new Vector3(x, 1.4f, 22.42f),
                new Vector3(2, 2.8f, 0.15f), wood);

            CreateCube("Janela", new Vector3(x + 3, 4, 22.40f),
                new Vector3(1.7f, 2, 0.15f), dark);
        }

        // Monumento e pista
        CreateCube("Base do Monumento", new Vector3(0, 0.45f, 0),
            new Vector3(3.5f, 0.9f, 3.5f), lightStone);

        CreateCube("Pedestal", new Vector3(0, 1.5f, 0),
            new Vector3(1.5f, 1.2f, 1.5f), lightStone);

        CreateSphere("Fragmento Dourado", new Vector3(0, 2.35f, 0),
            Vector3.one * 0.45f, gold);

        // Bancos
        for (int z = -12; z <= 12; z += 12)
        {
            CreateCube("Banco Assento", new Vector3(-10, 0.65f, z),
                new Vector3(3, 0.25f, 0.8f), wood);

            CreateCube("Banco Encosto", new Vector3(-10, 1.1f, z + 0.3f),
                new Vector3(3, 0.8f, 0.2f), wood);
        }

        // Arvores
        for (int z = -16; z <= 16; z += 8)
        {
            CreateTree(new Vector3(19, 0, z), wood, green);
            CreateTree(new Vector3(-19, 0, z), wood, green);
        }

        // Iluminacao publica
        for (int z = -15; z <= 15; z += 15)
        {
            CreateCylinder("Poste", new Vector3(12, 2, z),
                new Vector3(0.18f, 2, 0.18f), dark);

            CreateSphere("Luminaria", new Vector3(12, 4.1f, z),
                Vector3.one * 0.45f, gold);
        }

        // Personagem provisório
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Jogador Provisorio";
        player.transform.position = new Vector3(0, 1, -15);
        player.transform.SetParent(root);

        // Camera
        GameObject cameraObject = new GameObject("Camera Principal");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65;
        cameraObject.transform.position = new Vector3(0, 8, -23);
        cameraObject.transform.rotation = Quaternion.Euler(15, 0, 0);

        // Sol de fim de tarde
        GameObject sun = new GameObject("Sol Fim de Tarde");
        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.15f;
        sunlight.color = new Color(1f, 0.78f, 0.55f);
        sun.transform.rotation = Quaternion.Euler(42, -35, 0);

        RenderSettings.ambientLight = new Color(0.48f, 0.43f, 0.36f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.62f, 0.53f, 0.43f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.006f;

        // Efeito sobrenatural
        GameObject mystery = new GameObject("Luz Misteriosa");
        mystery.transform.position = new Vector3(0, 3, 0);

        Light mysteryLight = mystery.AddComponent<Light>();
        mysteryLight.type = LightType.Point;
        mysteryLight.range = 8;
        mysteryLight.intensity = 2;
        mysteryLight.color = new Color(0.25f, 0.65f, 1f);

        EditorSceneManager.SaveScene(
            scene,
            "Assets/_Project/Scenes/01_Praca_Sao_Francisco.unity"
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("SJDR: CENA CRIADA COM SUCESSO.");
    }

    private static void SceneAssetCheck()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Scenes"))
            AssetDatabase.CreateFolder("Assets/_Project", "Scenes");
    }

    private static Material CreateMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.name = name;
        material.color = color;

        return material;
    }

    private static GameObject CreateCube(
        string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(root);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    private static GameObject CreateSphere(
        string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name;
        obj.transform.SetParent(root);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    private static GameObject CreateCylinder(
        string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = name;
        obj.transform.SetParent(root);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    private static void CreateBuilding(
        string name, Vector3 position, Vector3 scale,
        Material facade, Material roof)
    {
        CreateCube(name, position + Vector3.up * (scale.y / 2),
            scale, facade);

        CreateCube(name + " Telhado",
            position + Vector3.up * (scale.y + 0.5f),
            new Vector3(scale.x + 1, 1, scale.z + 1), roof);
    }

    private static void CreateTree(
        Vector3 position, Material trunk, Material leaves)
    {
        CreateCylinder("Tronco",
            position + Vector3.up * 1.5f,
            new Vector3(0.5f, 1.5f, 0.5f), trunk);

        CreateSphere("Copa",
            position + Vector3.up * 3.5f,
            new Vector3(3, 3, 3), leaves);
    }
}
