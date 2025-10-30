using UnityEngine;

public class SpawnGhost : MonoBehaviour
{
    public GameObject ghostPrefab;      // Ghost prefab
    public Transform eyePos;            // CenterEyeAnchor transform
    public float spawnOffset = 2f;      // Distance in front of the player's view (or behind if negative)

    void Update()
    {
        // Detect right grip press (down event, not hold)
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch))
            Spawn();
    }

    void Spawn()
    {
        if (ghostPrefab == null || eyePos == null)
            return;

        // Calculate spawn position
        Vector3 spawnPos = eyePos.position + eyePos.forward * spawnOffset;

        // Face the player (rotate around Y so the ghost looks at the player)
        Vector3 lookDir = eyePos.position - spawnPos;
        lookDir.y = 0f; // keep upright
        Quaternion spawnRot = Quaternion.LookRotation(lookDir, Vector3.up);

        // Instantiate ghost
        Instantiate(ghostPrefab, spawnPos, spawnRot);
    }
}
