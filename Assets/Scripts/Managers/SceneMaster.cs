using MoreMountains.Feedbacks;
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

    public void LoadNewScene() {
        feelScenePlayer.PlayFeedbacksTopToBottom();
    }
}
