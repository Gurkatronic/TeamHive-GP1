using MoreMountains.Feedbacks;
using UnityEngine;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance;
    [SerializeField] MMF_Player relicDamagePlayer;


    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RelicTakingDamage() {
        relicDamagePlayer.PlayFeedbacks();
        ShakeAllControllers();
    }

    public void ShakeAllControllers() {
        for(int i = 0; i < 4; i++) {
            ControllerDetector.Instance.RumbleController(i, RumbleType.Strange);
        }
    }
}
