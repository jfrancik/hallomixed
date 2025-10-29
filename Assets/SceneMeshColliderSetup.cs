using UnityEngine;

public class SceneMeshColliderSetup : MonoBehaviour
{
    public void OnRoomMeshLoaded(MeshFilter meshFilter)
    {
        if (!meshFilter || !meshFilter.sharedMesh)
        {
            Debug.LogWarning("SceneMeshColliderSetup: no mesh yet!");
            return;
        }

        Debug.Log("SceneMeshColliderSetup: linking collider and hiding renderer.");

        var collider = meshFilter.GetComponent<MeshCollider>();
        if (!collider)
            collider = meshFilter.gameObject.AddComponent<MeshCollider>();

        collider.sharedMesh = meshFilter.sharedMesh;
        collider.convex = false;
        collider.isTrigger = false;
        collider.enabled = true;

        var renderer = meshFilter.GetComponent<MeshRenderer>();
        if (renderer) renderer.enabled = false;

        meshFilter.gameObject.layer = LayerMask.NameToLayer("Default");
    }
}