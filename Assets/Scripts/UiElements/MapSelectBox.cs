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

    [SerializeField] Material staticMaterial;
    [SerializeField] SceneMaster sceneMaster;
    [SerializeField] Image mapImage;
    [SerializeField] MMF_Player switchPlayer;
    [SerializeField] MeshRenderer tvMeshRend;

    public MapOption currentMap;

    public List<MapOption> mapOptions;

    int currentChoice = 0;
    Material[] tvMaterials;
    const int changePos = 1;

    private void Awake() {
        SaveMapOptions(mapOptions[currentChoice]);
        tvMaterials = tvMeshRend.materials;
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
        ShowStatic();
    }


    void SaveMapOptions(MapOption mapOption) {
        currentMap = mapOption;
        sceneMaster.ChangeDestination(currentMap.SceneName);
    }

    void ShowStatic() {
        tvMaterials[changePos] = staticMaterial;
        tvMeshRend.materials = tvMaterials;
        Invoke(nameof(ShowMap), 0.2f);
    }

    void ShowMap() {
        tvMaterials[changePos] = mapOptions[currentChoice].mapMat;
        tvMeshRend.materials = tvMaterials;
    }
}
