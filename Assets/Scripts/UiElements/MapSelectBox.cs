using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using MoreMountains.Feedbacks;

public class MapSelectBox : MonoBehaviour
{
    [Serializable]
    public class MapOption {
        public Material mapMat;
        public string SceneName;
    }

    [SerializeField] SceneMaster sceneMaster;
    [SerializeField] Image mapImage;
    [SerializeField] MMF_Player switchPlayer;
    [SerializeField] MeshRenderer tvMeshRend;

    public MapOption currentMap;

    public List<MapOption> mapOptions;

    int currentChoice = 0;

    private void Awake() {
        SaveMapOptions(mapOptions[currentChoice]);
    }

    public void ChangeMap(int step) {
        if(step < 0) {
            currentChoice--;
            if (currentChoice < 0)
                currentChoice = mapOptions.Count - 1;
        }
        else {
            currentChoice++;
            if (currentChoice >= mapOptions.Count)
                currentChoice = 0;
        }

        SaveMapOptions(mapOptions[currentChoice]);
    }


    void SaveMapOptions(MapOption mapOption) {
        currentMap = mapOption;
        Material[] tempMats = tvMeshRend.materials;

        sceneMaster.ChangeDestination(currentMap.SceneName);
    }
}
