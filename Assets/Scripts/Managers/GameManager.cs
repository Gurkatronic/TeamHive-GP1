using NaughtyAttributes;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField]
    Transform[] playerSpawns;
    [SerializeField] PlayerInputManager playerInputManager;
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] RoomEnemySpawner roomEnemySpawner;
    [SerializeField] public UiManager uiManager;
    [SerializeField] LoseScreenLogic LoseScreenLogic;
    [SerializeField] SceneMaster sceneMaster;
    [SerializeField] SessionPackage currentSession;
    [SerializeField] PlayableCharacterScriptableObject[] debugPlayerScripts;
    [SerializeField] PlayerSounds[] debugPlayerSounds;
    [SerializeField] Material[] outlineColors;
    int currentPlayerCount;
    public bool debugmode = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        debugPlayerSounds = new PlayerSounds[debugPlayerScripts.Length];
        for(int i = 0; i < debugPlayerScripts.Length; i++) {
            debugPlayerSounds[i] = debugPlayerScripts[i].playerSounds;
        }
        

        if (roomEnemySpawner == null) {
            roomEnemySpawner = FindAnyObjectByType<RoomEnemySpawner>();
        }
    }

    private void Start() {
        

        if (!debugmode) {
            Debug.Log("Starting session");
            SessionPackage sessionPackage = PersistantMemory.Instance.StartSession();
            currentSession = sessionPackage;
            currentPlayerCount = sessionPackage.playerSlots.Count;
            scoreManager = new(currentPlayerCount);
            Debug.Log("playerCount: " + currentPlayerCount);
            uiManager.ShowUi(currentPlayerCount);
        }
        else {
            ControllerDetector.Instance.SaveControllers();
            TestSessionPackage();
            TestSpawnPlayers();
        }
    }

    [Button("Test start with session package")]
    public void TestSessionPackage() {
        SessionPackage sessionPackage = PersistantMemory.Instance.StartSession();
        currentSession = sessionPackage;
        if(debugmode) {
            currentSession.activePlayers = debugPlayerScripts.ToList();
        }
        currentPlayerCount = sessionPackage.playerSlots.Count;
        scoreManager = new(currentPlayerCount);
        Debug.Log("playerCount: " + currentPlayerCount);
        uiManager.ShowUi(currentPlayerCount);
    }

    [Button("SpawnPrefabs with scriptableobjs")]
    public void TestSpawnPlayers() {
        for(int i = 0; i < currentSession.playerSlots.Count; i++) {
            PlayerSlot playerSlot = currentSession.playerSlots[i];
            GameObject prefab = currentSession.activePlayers[i].characterPrefab;
            PlayerInput player = PlayerInput.Instantiate(prefab, playerIndex: playerSlot.slotIndex, controlScheme: "Gamepad", pairWithDevice: playerSlot.gamepad);
            player.transform.position = playerSpawns[i].position;
            PlayerLogic pLogic = player.GetComponent<PlayerLogic>();
            if (debugPlayerSounds[i] != null) {
                pLogic.SendAudioClips(debugPlayerSounds[i]);
                pLogic.SetOutlineMaterial(outlineColors[i]);
            }
            else {
                Debug.Log("Debug player scripts player sound is empty");
            }

            if (pLogic == null) {
                Debug.Log("Player logic can not be found on the spawned player.");
                // <---------------------------------------------------------------THIS IS JUST DEBUG
                
            }
            else {
                pLogic.playerIndex = i;
            }
        }
        SoundManager.Instance.AmbienceStart();
        LoseScreenLogic.RollImage();

        scoreManager = new(currentPlayerCount);
    }

    public void RelicPickStart() {
        uiManager.StartClock();
        SoundManager.Instance.FadeInMusic();
        roomEnemySpawner.spawnActive = true;
    }

    public void KickPlayer() {
        
    }

    public void GameLost() {
        uiManager.GameOverShow();
        SoundManager.Instance.StopMusic();
        //Time.timeScale = 0;
    }

    public void GameWon() {
        uiManager.GameWonShow();
        SoundManager.Instance.StopMusic();
        //Time.timeScale = 0;
    }

    public void RestartPrototype() {
        Application.Quit();
    }

    [Button("Try load scene")]
    public void StartNewScene() {
        roomEnemySpawner.UnloadEnemies();
        sceneMaster.LoadNewScene();
    }

}
