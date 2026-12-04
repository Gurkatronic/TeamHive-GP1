using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using Random = UnityEngine.Random;

public class LoseScreenLogic : MonoBehaviour
{
    [SerializeField] Sprite regularLoss;
    [SerializeField] Sprite[] easterEggLoss;

    [SerializeField] Image screenWindow;

    [SerializeField] float easterEggChance = 0.05f;


    public void RollImage() {
        float rollvalue = Random.Range(0f, 1f);

        if (rollvalue <= easterEggChance)
            screenWindow.sprite = PickEaster();
        else
            screenWindow.sprite = regularLoss;
    }

    Sprite PickEaster() {
        int max = easterEggLoss.Length;
        if (max <= 0)
            return null;

        int pick = Random.Range(0, max);
        return easterEggLoss[pick]; 
    }
}
