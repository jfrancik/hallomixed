using NUnit.Framework.Internal;
using UnityEngine;

public class SpawnPumpkin : MonoBehaviour
{
    public GameObject pumpkinPrefab;  // Assign your pumpkin prefab here
    public float spawnOffset = 0.2f;  // Offset above the controller to spawn the pumpkin
    public Transform trackingSpace;   // Assign OVRCameraRig.transform (or OVRManager.instance.transform)

    void Update()
    {
        // Check if the "A" button (OVRButton.One) on the right controller is pressed
        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch))  // OVRButton.One is the "A" button
        {
            SpawnPumpkinAtController();
        }
    }

    void SpawnPumpkinAtController()
    {
        // Get local tracking-space pose of the controller
        Vector3 localPos = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
        Quaternion localRot = OVRInput.GetLocalControllerRotation(OVRInput.Controller.RTouch);

        // Convert to world space using the tracking space transform
        Vector3 worldPos = trackingSpace.TransformPoint(localPos);
        Quaternion worldRot = trackingSpace.rotation * localRot;

        // Apply upward offset relative to the controller’s rotation
        Vector3 spawnPos = worldPos + worldRot * Vector3.forward * spawnOffset;

        // Instantiate the pumpkin prefab
        Instantiate(pumpkinPrefab, spawnPos, pumpkinPrefab.transform.rotation);
    }
}

