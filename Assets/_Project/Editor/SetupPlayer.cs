using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupPlayer
{
    [MenuItem("SJDR/Configurar Jogador")]
    public static void Configure()
    {
        const string scenePath =
            "Assets/_Project/Scenes/01_Praca_Sao_Francisco.unity";

        var scene = EditorSceneManager.OpenScene(scenePath);

        GameObject player = GameObject.Find("Jogador Provisorio");

        if (player == null)
        {
            Debug.LogError("SJDR: Jogador Provisorio não encontrado.");
            return;
        }

        if (player.GetComponent<CharacterController>() == null)
            player.AddComponent<CharacterController>();

        if (player.GetComponent<PlayerController>() == null)
            player.AddComponent<PlayerController>();

        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("SJDR: Câmera principal não encontrada.");
            return;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("SJDR: Jogador configurado com sucesso.");
    }
}