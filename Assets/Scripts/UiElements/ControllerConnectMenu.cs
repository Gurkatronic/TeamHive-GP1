using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

public class ControllerConnectMenu : MonoBehaviour
{
    [SerializeField] Image attackButton;
    [SerializeField] Image dodgeButton;
    [SerializeField] Image dropButton;
    [SerializeField] Image controllerImage;
    [SerializeField] Sprite buttonConnectImage;

    [SerializeField] MMF_Player bumpUpPlayer;
    [SerializeField] MMF_Player bumpDownPlayer;
    public bool showing = false;

    private void Awake() {
        controllerImage.sprite = buttonConnectImage;
    }

    public void FillImages(Sprite attack, Sprite dodge, Sprite drop,  Sprite controller) {
        attackButton.sprite = attack;
        dodgeButton.sprite = dodge;
        dropButton.sprite = drop;
        controllerImage.sprite = controller;
        bumpUpPlayer.PlayFeedbacks();
        showing = true;
    }

    public void Disconnected() {
        bumpDownPlayer.PlayFeedbacks();
    }

    public void ResetBox() {
        //reset the window when switching screens
    }
}
