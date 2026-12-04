using UnityEngine;
using System.Collections.Generic;

public class AutoColliderGeneratorG3 : MonoBehaviour
{
    [Header("Déclenchement")]
    [Tooltip("Décoche si ton .glb est chargé à l'exécution : appelle alors AddColliders() toi-même une fois le chargement terminé.")]
    public bool addOnStart = true;

    [Header("Cibles")]
    public bool includeInactive = true;
    [Tooltip("Ajoute aussi des colliders sur les MeshFilter/MeshRenderer classiques (le .glb en contient souvent).")]
    public bool includeStaticMeshes = true;

    [Header("Exclusions")]
    public List<Renderer> renderersToIgnore = new List<Renderer>();
    [Tooltip("Ignore un objet si son nom contient l'un de ces mots.")]
    public List<string> ignoreNameKeywords = new List<string>();
    [Tooltip("Ignore un objet si TOUS ses matériaux contiennent l'un de ces mots (effets additifs, lumières, etc.).")]
    public List<string> ignoreMaterialKeywords = new List<string> { "[add]", "_add_" };

    [Header("Collider")]
    [Tooltip("Fige la pose actuelle du skinned mesh (BakeMesh) au lieu d'utiliser la bind pose.")]
    public bool bakePose = true;
    public bool convex = false;
    [Tooltip("Laisse vide pour ne pas changer le layer.")]
    public string layerName = "";

    private readonly List<Mesh> bakedMeshes = new List<Mesh>();
    private readonly List<MeshCollider> createdColliders = new List<MeshCollider>();

    void Start()
    {
        if (addOnStart) AddColliders();
    }

    [ContextMenu("Générer les colliders")]
    public void AddColliders()
    {
        int layer = string.IsNullOrEmpty(layerName) ? -1 : LayerMask.NameToLayer(layerName);
        if (!string.IsNullOrEmpty(layerName) && layer < 0)
            Debug.LogWarning($"Layer '{layerName}' introuvable, le layer ne sera pas modifié.");

        int added = 0;

        foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive))
        {
            if (ShouldIgnore(smr)) continue;
            if (smr.sharedMesh == null)
            {
                Debug.LogWarning($"Pas de mesh sur {smr.gameObject.name}, skip.");
                continue;
            }

            Mesh mesh = smr.sharedMesh;
            if (bakePose)
            {
                mesh = new Mesh { name = smr.sharedMesh.name + "_colliderBake" };
                // false : le scale du Transform est appliqué par le MeshCollider lui-même
                smr.BakeMesh(mesh, false);
                bakedMeshes.Add(mesh);
            }

            if (AddCollider(smr.gameObject, mesh, layer)) added++;
        }

        if (includeStaticMeshes)
        {
            foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>(includeInactive))
            {
                MeshRenderer mr = mf.GetComponent<MeshRenderer>();
                if (mr == null || ShouldIgnore(mr)) continue;
                if (mf.sharedMesh == null) continue;

                if (AddCollider(mf.gameObject, mf.sharedMesh, layer)) added++;
            }
        }

        Debug.Log($"AutoColliderGenerator : {added} MeshCollider(s) ajouté(s).");
    }

    bool AddCollider(GameObject go, Mesh mesh, int layer)
    {
        if (go.GetComponent<Collider>() != null) return false; // déjà un collider

        MeshCollider mc = go.AddComponent<MeshCollider>();
        mc.sharedMesh = mesh;
        mc.convex = convex;
        if (layer >= 0) go.layer = layer;

        createdColliders.Add(mc);
        return true;
    }

    bool ShouldIgnore(Renderer r)
    {
        if (renderersToIgnore.Contains(r)) return true;

        foreach (string k in ignoreNameKeywords)
            if (!string.IsNullOrEmpty(k) && r.gameObject.name.Contains(k)) return true;

        // Ignoré seulement si tous les matériaux correspondent (on ne peut pas
        // séparer les sous-meshes d'un même MeshCollider)
        Material[] mats = r.sharedMaterials;
        if (mats.Length > 0 && ignoreMaterialKeywords.Count > 0)
        {
            bool allMatch = true;
            foreach (Material m in mats)
            {
                if (m == null || !MatchesKeyword(m.name)) { allMatch = false; break; }
            }
            if (allMatch) return true;
        }
        return false;
    }

    bool MatchesKeyword(string materialName)
    {
        foreach (string k in ignoreMaterialKeywords)
            if (!string.IsNullOrEmpty(k) && materialName.Contains(k)) return true;
        return false;
    }

    [ContextMenu("Supprimer les colliders générés")]
    public void ClearColliders()
    {
        foreach (MeshCollider mc in createdColliders)
            if (mc != null) Destroy(mc);
        createdColliders.Clear();

        foreach (Mesh m in bakedMeshes)
            if (m != null) Destroy(m);
        bakedMeshes.Clear();
    }

    void OnDestroy()
    {
        foreach (Mesh m in bakedMeshes)
            if (m != null) Destroy(m);
    }
}