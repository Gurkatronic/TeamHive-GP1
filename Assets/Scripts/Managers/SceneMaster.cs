using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMaster : MonoBehaviour
{
    MMF_Player feelScenePlayer;
    MMF_LoadScene loadSceneComponent;
    const string menuName = "MainMenu";

    private void Awake() {
        feelScenePlayer = GetComponent<MMF_Player>();
        loadSceneComponent = feelScenePlayer.GetFeedbackOfType<MMF_LoadScene>();
    }
    public void ChangeDestination(string sceneName) {
        loadSceneComponent.DestinationSceneName = sceneName;

    }

    [Button("load Scene")]
    public void LoadNewScene() {
        feelScenePlayer.Initialization();
        feelScenePlayer.PlayFeedbacksTopToBottom();
    }

    public void LoadMainMenu() {
        loadSceneComponent.LoadingSceneName = menuName;
        LoadNewScene();
    }

    public void ReloadScene() {
        Scene scene = SceneManager.GetActiveScene();
        string sceneName = scene.name;
        Debug.Log("reload this scene: " + sceneName);
        ChangeDestination(sceneName);
        LoadNewScene();
    }
}
