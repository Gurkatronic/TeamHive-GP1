using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using System.Collections.Generic;

public class ControllerConnectScreen : MonoBehaviour
{
    public ControllerConnectMenu[] controllerConnectMenus;
    public MultiplayerEventSystem multiplayerEventSystem;
    [SerializeField] AudioSource characterVoiceSource;
    ControllerDetector controllerDetector;

    public Button switchLeft;
    public Button switchRight;
    public Button startGameButton;

    [SerializeField] List<PlayableCharacterScriptableObject> playableCharacters = new();
    int activePlayers = 0;

    private void Awake() {
        controllerDetector = ControllerDetector.Instance;
        controllerDetector.ChangeState(ControllerDetectorState.Gameplay);
        multiplayerEventSystem.SetSelectedGameObject(switchLeft.gameObject);
        //multiplayerEventSystem.SetSelectedGameObject();

    }

    private void Update() {
        PlayerSlot[] playerSlots = controllerDetector.slots;

        if(playerSlots == null) {
            Debug.Log("Slots null");
            return;
        }

        for(int i = 0; i < playerSlots.Length; i++) {
            if (playerSlots[i].isConnected && !controllerConnectMenus[i].showing) {
                ControllerGlyphsScriptableObject controllerGlyphs = playerSlots[i].controllerGlyphs;
                controllerConnectMenus[i].ControllerInfo(i, playerSlots[i].gamepad, this);
                controllerConnectMenus[i].PlayableCharacterLockIn(playableCharacters[i]);
                controllerConnectMenus[i].FillImages(controllerGlyphs.GetControllerGlyph(ControllerButtons.ButtonWest),
                                                     controllerGlyphs.GetControllerGlyph(ControllerButtons.ButtonSouth),
                                                     controllerGlyphs.GetControllerGlyph(ControllerButtons.ButtonEast),
                                                     controllerGlyphs.GetControllerGlyph(ControllerButtons.ControllerSymbol));
                activePlayers++;
                SelectCharacterVoice(i);
            }
        }

        if(activePlayers >= 2) {
            startGameButton.interactable = true;
        }
        else {
            startGameButton.interactable = false;
        }

        if(multiplayerEventSystem.currentSelectedGameObject == null) {
            multiplayerEventSystem.SetSelectedGameObject(switchLeft.gameObject);

        }
    }

    void SelectCharacterVoice(int playerIndex) {
        PlayerSounds pSounds = playableCharacters[playerIndex].playerSounds;
        characterVoiceSource.PlayOneShot(pSounds.soundDict[PlayerSoundType.CharacterSelect]);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="playerIndex">The controller slot</param>
    /// <param name="charIndex">the character in the list</param>
    /// <param name="direction">left or right</param>
    public void SwitchCharacter(int playerIndex, int charIndex, int direction) {
        int maxPlayables = playableCharacters.Count-1;
        int newChoice = charIndex += direction;

        if (newChoice > maxPlayables)
            newChoice = 0;
        if (newChoice < 0)
            newChoice = maxPlayables;
        GameObject fbxSkin = playableCharacters[newChoice].fbxSkin;

        //Here there should be check to see if the character is unlocked.
        //For now just have it unlocked
        
        controllerConnectMenus[playerIndex].SwitchSkin(fbxSkin);
        controllerConnectMenus[playerIndex].characterSlot = newChoice;
        controllerConnectMenus[playerIndex].PlayableCharacterLockIn(playableCharacters[newChoice]);

    }
}
