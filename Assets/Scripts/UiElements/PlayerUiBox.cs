using DamageNumbersPro;
using MoreMountains.Feedbacks;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUiBox : MonoBehaviour
{
    [SerializeField] Image playerBar;
    [SerializeField] Image healthBarFill;
    [SerializeField] Image rageBarFill;
    [SerializeField] TextMeshProUGUI scoreMesh;
    [SerializeField] DamageNumberGUI pointPop;

    [SerializeField] MMF_Player healthBarFeelPlayer;
    MMF_ImageFill healthbarComponent;
    [SerializeField] MMF_Player rageBarFeelPlayer;
    MMF_ImageFill ragebarComponent;

    [SerializeField] MMF_Player numberFeelPlayer;
    MMF_TMPCountTo counterFeedback;
    public int currentScore = 0;

    public float testHP = 0.2f;
    public float testRage = 0.2f;

    private void Awake() {
        counterFeedback     = numberFeelPlayer.GetFeedbackOfType<MMF_TMPCountTo>();
        healthbarComponent  = healthBarFeelPlayer.GetFeedbackOfType<MMF_ImageFill>();
        ragebarComponent    = rageBarFeelPlayer.GetFeedbackOfType<MMF_ImageFill>();
    }


    public void FillBox() {
        //healthBar.SnapHealth(0);
        //healthBar.SetHealth(1);
        //take in player information and fill the boxes accordingly
        currentScore = 0; // can be changed so save previous levels or something
        scoreMesh.text = currentScore.ToString();
        rageBarFill.fillAmount = 0;
        gameObject.SetActive(true);
    }

    public void AddScore(int amount) {
        counterFeedback.CountFrom = currentScore;
        currentScore += amount;
        counterFeedback.CountTo = currentScore;
        //numberFeelPlayer.Initialization();
        numberFeelPlayer.PlayFeedbacks();
        //added some basic floating number to the Ui part. This is a prefab that can be modified.
        DamageNumber newPop = pointPop.SpawnGUI(scoreMesh.rectTransform, new Vector3(0, 0, 0), amount);
        //scoreMesh.text = currentScore.ToString(); //Maybe some counter animation can be added here
    }

    public void SetHealth(float newValue) {
        healthbarComponent.CurveRemapZero = healthBarFill.fillAmount;
        healthbarComponent.CurveRemapOne = newValue;
        healthBarFeelPlayer.PlayFeedbacks();
    }

    public void SetRage(float newValue) {
        ragebarComponent.CurveRemapZero = rageBarFill.fillAmount;
        ragebarComponent.CurveRemapOne = newValue;
        rageBarFeelPlayer.PlayFeedbacks();
    }

    [Button("Test popping numbers")]
    public void TestNumberPop() {
        int amount = Random.Range(10, 50);
        DamageNumber newPop = pointPop.SpawnGUI(scoreMesh.rectTransform, new Vector3(0, 0, 0), amount);
    }

    [Button("Test healing")]
    public void TestHeal() {
        SetHealth(testHP);
    }
    [Button("Test rageing")]
    public void TestRage() {
        SetRage(testRage);
    }
}
