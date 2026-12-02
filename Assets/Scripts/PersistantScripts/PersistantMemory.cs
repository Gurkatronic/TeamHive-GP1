using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class SessionPackage
{
    public List<PlayerSlot> playerSlots = new();
    public List<PlayableCharacterScriptableObject> activePlayers = new();
    public List<CharacterSelection> selectedCharacters = new();
}
[Serializable]
public class CharacterSelection
{
    public int slotIndex;
    public int playableCharacter;

    public CharacterSelection(int slotIndex, int playableCharacter)
    {
        this.slotIndex = slotIndex;
        this.playableCharacter = playableCharacter;
    }
}

public class PersistantMemory : MonoBehaviour
{
    public static PersistantMemory Instance;
    [SerializeField] SessionPackage debugPackage;
    [SerializeField] SessionPackage lastSessionPackage;
    public bool DebugMode = false;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this);
    }

    public SessionPackage StartSession()
    {
        return lastSessionPackage;
        //if (DebugMode)
        //    return debugPackage;
        //return lastSessionPackage; //need a way to check if the last session package is truly null
    }

    /// <summary>
    /// This should take in the characters that have been chosen in main menu. Should happen on locking in.
    /// </summary>
    public void SaveControllers(List<PlayerSlot> playerSlots)
    {
        lastSessionPackage.playerSlots = playerSlots;
        Debug.Log(playerSlots);
    }

    public void SavePlayableCharacter(int playableCharacter, int slotIndex)
    {

        lastSessionPackage.selectedCharacters.RemoveAll(
            selection => selection.slotIndex == slotIndex
        );

        lastSessionPackage.selectedCharacters.Add(
            new CharacterSelection(slotIndex, playableCharacter)
        );
    }
    public int GetSelectedCharacter(int slotIndex)
    {
        CharacterSelection selection = lastSessionPackage.selectedCharacters.Find(x => x.slotIndex == slotIndex);

        return selection != null ? selection.playableCharacter : -1;
    }

    public void CreateSession()
    {

    }
}
