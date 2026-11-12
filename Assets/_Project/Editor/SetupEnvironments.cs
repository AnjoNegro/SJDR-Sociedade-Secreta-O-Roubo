
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupEnvironments
{
    [MenuItem("SJDR/Preparar Ambientes")]
    public static void Prepare()
    {
        const string scenePath =
            "Assets/_Project/Scenes/01_Praca_Sao_Francisco.unity";

        var scene = EditorSceneManager.OpenScene(scenePath);

        GameObject player = GameObject.Find("Jogador Provisorio");
        if (player == null)
        {
            Debug.LogError("SJDR: Jogador não encontrado.");
            return;
        }

        GameObject plaza = GameObject.Find("AMBIENTE_PRACA");

        if (plaza == null)
            plaza = new GameObject("AMBIENTE_PRACA");

        GameObject barbara = GetOrCreate(
            "INTERIOR_CASA_BARBARA_HELIODORA");

        GameObject barao = GetOrCreate(
            "INTERIOR_CASA_DO_BARAO");

        GameObject oldRoot = GameObject.Find("CENARIO_SJDR");

        if (oldRoot != null)
        {
            player.transform.SetParent(null, true);

            while (oldRoot.transform.childCount > 0)
            {
                Transform child = oldRoot.transform.GetChild(0);

                if (child.gameObject == player)
                    child.SetParent(null, true);
                else
                    child.SetParent(plaza.transform, true);
            }

            Object.DestroyImmediate(oldRoot);
        }

        MoveToPlaza("Sol Fim de Tarde", plaza.transform);
        MoveToPlaza("Luz Misteriosa", plaza.transform);

        barbara.SetActive(false);
        barao.SetActive(false);
        plaza.SetActive(true);

        EnvironmentManager manager =
            Object.FindFirstObjectByType<EnvironmentManager>();

        if (manager == null)
        {
            GameObject managerObject =
                new GameObject("GERENCIADOR_DE_AMBIENTES");

            manager =
                managerObject.AddComponent<EnvironmentManager>();
        }

        manager.Configure(plaza, barbara, barao);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("SJDR: Ambientes organizados com sucesso.");
    }

    private static GameObject GetOrCreate(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj == null)
            obj = new GameObject(objectName);

        return obj;
    }

    private static void MoveToPlaza(
        string objectName, Transform destination)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj != null)
            obj.transform.SetParent(destination, true);
    }
}
