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
    }
}
