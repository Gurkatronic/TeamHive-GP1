using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

public class UiHandDisplay : MonoBehaviour
{
    [SerializeField] Image[] handImage;
    [SerializeField] Sprite[] handSprites;
    [SerializeField] MMF_Player feelPlayer;

    int maxHealth;
    int currentHp;
    int currentImage = 0;


    public void Awake() {
        feelPlayer = GetComponent<MMF_Player>();
        for(int i = 0; i < handImage.Length; i++) { //Set it to the start image
            handImage[i].sprite = handSprites[currentImage];
        }
    }

    public void InitializeHand(int maxHp) {

        maxHealth = maxHp;
        currentHp = maxHealth;
    }

    public void TakeDamage() {
        currentHp -= 1;
        currentImage++;
        feelPlayer.PlayFeedbacks();
        for (int i = 0; i < handImage.Length; i++) { //Set it to the start image
            if (currentImage >= handSprites.Length)
                break;
            handImage[i].sprite = handSprites[currentImage];
        }
    }
}
