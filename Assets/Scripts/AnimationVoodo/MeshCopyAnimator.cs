using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class MeshCopyAnimator : MonoBehaviour {
    public Animator TargetAnimator;
    public SkinnedMeshRenderer TargetRenderer;
    public Transform TargetSkeletonRoot;
    public GameObject SourceFbxPrefab;
    public Material OutlineMaterial;
    public bool IncludeOutline = true;
    public bool ApplyOnStart = true;

    private GameObject SpawnedSourceInstance;

    void Start() {
        if (ApplyOnStart && SourceFbxPrefab != null) {
            ApplySkinFromFbx(SourceFbxPrefab, IncludeOutline);
        }
    }

    public void SetOutlineEnabled(bool enabled) {
        IncludeOutline = enabled;

        if (TargetRenderer == null) {
            return;
        }

        if (SourceFbxPrefab != null) {
            ApplySkinFromFbx(SourceFbxPrefab, IncludeOutline);
        }
        else {
            ApplyOutlineToRenderer(TargetRenderer, OutlineMaterial, IncludeOutline);
        }
    }

    [Button("Swap skin")]
    public void ChangeSkin() {
        ApplySkinFromFbx(SourceFbxPrefab, IncludeOutline);
    }

    public void ApplySkinFromFbx(GameObject fbxAssetOrPrefab) {
        ApplySkinFromFbx(fbxAssetOrPrefab, IncludeOutline);
    }

    public void ApplySkinFromFbx(GameObject fbxAssetOrPrefab, bool includeOutline) {
        if (fbxAssetOrPrefab == null || TargetAnimator == null || TargetRenderer == null || TargetSkeletonRoot == null) {
            Debug.LogWarning("FbxSkinSwitcher is missing required references.");
            return;
        }

        IncludeOutline = includeOutline;

        if (SpawnedSourceInstance != null) {
            Destroy(SpawnedSourceInstance);
        }

        // Instantiate the FBX inactive to extract its renderer, bones, and avatar
        SpawnedSourceInstance = Instantiate(fbxAssetOrPrefab);
        SpawnedSourceInstance.SetActive(false);

        SkinnedMeshRenderer sourceRenderer = SpawnedSourceInstance.GetComponentInChildren<SkinnedMeshRenderer>(true);
        Animator sourceAnimator = SpawnedSourceInstance.GetComponentInChildren<Animator>(true);

        if (sourceRenderer == null) {
            Debug.LogWarning("No SkinnedMeshRenderer found inside the selected FBX.");
            Destroy(SpawnedSourceInstance);
            return;
        }

        // Copy mesh and rendering settings
        TargetRenderer.sharedMesh = sourceRenderer.sharedMesh;
        TargetRenderer.updateWhenOffscreen = sourceRenderer.updateWhenOffscreen;

        // Build materials list with or without the outline material
        BuildMaterialsList(TargetRenderer, sourceRenderer.sharedMaterials, OutlineMaterial, IncludeOutline);

        // Build a lookup of bones under the target skeleton
        Dictionary<string, Transform> targetBoneMap = new Dictionary<string, Transform>();
        foreach (Transform boneTransform in TargetSkeletonRoot.GetComponentsInChildren<Transform>(true)) {
            if (!targetBoneMap.ContainsKey(boneTransform.name)) {
                targetBoneMap.Add(boneTransform.name, boneTransform);
            }
        }

        // Remap root bone
        if (sourceRenderer.rootBone != null && targetBoneMap.TryGetValue(sourceRenderer.rootBone.name, out Transform matchedRoot)) {
            TargetRenderer.rootBone = matchedRoot;
        }
        else {
            TargetRenderer.rootBone = TargetSkeletonRoot;
        }

        // Remap every bone in the SkinnedMeshRenderer bone array
        Transform[] sourceBones = sourceRenderer.bones;
        Transform[] remappedBones = new Transform[sourceBones.Length];

        for (int i = 0; i < sourceBones.Length; i++) {
            Transform currentSourceBone = sourceBones[i];
            if (currentSourceBone != null && targetBoneMap.TryGetValue(currentSourceBone.name, out Transform matchedBone)) {
                remappedBones[i] = matchedBone;
            }
            else {
                remappedBones[i] = TargetRenderer.rootBone;
            }
        }

        TargetRenderer.bones = remappedBones;

        // Apply the FBX's Avatar if present and rebind the Animator
        if (sourceAnimator != null && sourceAnimator.avatar != null) {
            TargetAnimator.avatar = sourceAnimator.avatar;
        }

        TargetAnimator.Rebind();
        TargetAnimator.Update(0f);

        Destroy(SpawnedSourceInstance);
    }

    private void BuildMaterialsList(SkinnedMeshRenderer renderer, Material[] baseMaterials, Material outlineMat, bool includeOutline) {
        List<Material> materialList = new List<Material>();

        if (baseMaterials != null) {
            foreach (Material mat in baseMaterials) {
                if (mat != null && mat != outlineMat && !materialList.Contains(mat)) {
                    materialList.Add(mat);
                }
            }
        }

        if (includeOutline && outlineMat != null && !materialList.Contains(outlineMat)) {
            materialList.Add(outlineMat);
        }

        renderer.sharedMaterials = materialList.ToArray();
    }

    private void ApplyOutlineToRenderer(SkinnedMeshRenderer renderer, Material outlineMat, bool includeOutline) {
        BuildMaterialsList(renderer, renderer.sharedMaterials, outlineMat, includeOutline);
    }
}