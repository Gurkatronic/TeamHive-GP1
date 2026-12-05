using MoreMountains.Feedbacks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControllerConnectMenu : MonoBehaviour
{
    [SerializeField] Image attackButton;
    [SerializeField] Image dodgeButton;
    [SerializeField] Image dropButton;
    [SerializeField] Image controllerImage;
    [SerializeField] Sprite buttonConnectImage;
    [SerializeField] MeshCopyAnimator characterSwapper;
    [SerializeField] RawImage rawImage;
    [SerializeField] Texture lockTexture;
    private Texture characterRender;

    [SerializeField] MMF_Player bumpUpPlayer;
    [SerializeField] MMF_Player bumpDownPlayer;
    public bool showing = false;
    public bool lockedChar = false;

    ControllerConnectScreen connectScreen;
    public PlayableCharacterScriptableObject pickedPlayableCharacter;
    int playerIndex;
    public int characterSlot;
    Gamepad gamepad;

    private void Awake() {
        controllerImage.sprite = buttonConnectImage;
        characterRender = rawImage.texture;
    }

    public void ControllerInfo(int playerIndex, Gamepad gamepad, ControllerConnectScreen connectScreen) {
        this.playerIndex = playerIndex;
        this.gamepad = gamepad;
        this.connectScreen = connectScreen;

        characterSlot = playerIndex;
    }

    public void PlayableCharacterLockIn(PlayableCharacterScriptableObject playableChar) {
        pickedPlayableCharacter = playableChar;
        lockedChar = true;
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

    public void SwitchSkin(GameObject fbxSkin) {
        characterSwapper.ApplySkinFromFbx(fbxSkin);
    }

    [Button("Show lock")]
    public void ShowLock() {
        rawImage.texture = lockTexture;
    }

    [Button("Show Character")]
    public void ShowCharacter() {
        rawImage.texture = characterRender;
    }

    [Button("< Character")]
    public void SkinMoveLeft() {
        lockedChar = false;
        connectScreen.SwitchCharacter(playerIndex, characterSlot, -1);
    }
    [Button("Character >")]
    public void SkinMoveRight() {
        lockedChar = false;
        connectScreen.SwitchCharacter(playerIndex, characterSlot, 1);
    }
}
