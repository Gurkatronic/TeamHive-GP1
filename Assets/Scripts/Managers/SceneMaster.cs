using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEngine;

public class SceneMaster : MonoBehaviour
{
    MMF_Player feelScenePlayer;
    MMF_LoadScene loadSceneComponent;

    private void Awake() {
        feelScenePlayer = GetComponent<MMF_Player>();
        loadSceneComponent = feelScenePlayer.GetFeedbackOfType<MMF_LoadScene>();
    }
    public void ChangeDestination(string sceneName) {
        loadSceneComponent.LoadingSceneName = sceneName;

    }

    [Button("load Scene")]
    public void LoadNewScene() {
        feelScenePlayer.Initialization();
        feelScenePlayer.PlayFeedbacksTopToBottom();
    }
}
