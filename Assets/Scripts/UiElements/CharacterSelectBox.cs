using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using static Unity.Burst.Intrinsics.X86.Avx;

public class CharacterSelectBox : MonoBehaviour
{
    public bool connectedPlayer = false;
    public bool lockedIn = false;
    private int slotIndex;
    private Gamepad gamepad;

    public GameObject[] playableCharactersPrefab;
    [SerializeField] GameObject disconnectedBlocker;
    [SerializeField] GameObject lockedInScreen;

    public List<GameObject> characterList;
    public Transform characterDisplayPoint;
    private int characterIndex;

    public void SelectCharacter()
    {
        characterList = new List<GameObject>();

        foreach (var characters in playableCharactersPrefab)
        {
            GameObject character = Instantiate(characters, characterDisplayPoint.position, Quaternion.identity); 
            SetLayerAllChildren(character, 11);
            character.SetActive(false);
            character.transform.SetParent(characterDisplayPoint);
            characterList.Add(character);
        }

        ShowCharacter();
    }
    public static void SetLayerAllChildren(GameObject character, int layer)
    {
        if (character == null) return;

        Transform[] children = character.GetComponentsInChildren<Transform>(includeInactive: true);
        foreach (Transform child in children)
        {
            child.gameObject.layer = layer;
        }
    }
    public void ShowCharacter()
    {
        characterList[characterIndex].SetActive(true);
    }
    public void OnClickNextRight()
    {
        characterList[characterIndex].SetActive(false);
        if (characterIndex < characterList.Count - 1)
        {
            ++characterIndex;
        }
        else
        {
            characterIndex = 0;
        }

        ShowCharacter();
    }
    public void OnClickNextLeft()
    {
        characterList[characterIndex].SetActive(false);
        if (characterIndex == 0)
        {
            characterIndex = characterList.Count - 1;
        }
        else
        {
            --characterIndex;
        }

        ShowCharacter();
    }
    public void ActivateSelect(int slotIndex, Gamepad gamepad)
    { //might have to pass the gamepad here to allow for changing buttons here.
        this.slotIndex = slotIndex;
        this.gamepad = gamepad;
        if (!connectedPlayer) SelectCharacter();
        connectedPlayer = true;
        disconnectedBlocker.SetActive(false);
    }

    public void DisconnectPlayer()
    { //Remove hooks here.
        gamepad = null;
        connectedPlayer = false;
        lockedIn = false;
        lockedInScreen.SetActive(false);
        disconnectedBlocker.SetActive(true);
        foreach (var characters in characterList)
        {
            Destroy(characters);
        }
    }

    private void Update()
    {
        if (!connectedPlayer || gamepad == null) return;

        if (gamepad.buttonEast.wasPressedThisFrame)
        {
            if (lockedIn)
                LockOut();
            else
            {
                ControllerDetector.Instance.PlayerDisconnect(slotIndex);
            }
        }

        if (gamepad.buttonSouth.wasPressedThisFrame)
        {
            if (lockedIn)
                return;
            else
            {
                LockIn();
            }
        }
    }

    void LockIn()
    {
        lockedIn = true;
        lockedInScreen.SetActive(true);
        PersistantMemory.Instance.SavePlayableCharacter(characterIndex);
        Debug.Log("locked in");
    }

    void LockOut()
    {
        lockedIn = false;
        lockedInScreen.SetActive(false);
    }
}



