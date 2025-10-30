using UnityEngine;

public class SpawnPumpkin : MonoBehaviour
{
    public GameObject pumpkinPrefab;  // Assign your pumpkin prefab here
    public float spawnOffset = 0.2f;  // Offset above the controller to spawn the pumpkin
    public Transform trackingSpace;   // Assign OVRCameraRig.transform (or OVRManager.instance.transform)

    public Transform controllerTransform;

    private GameObject heldPumpkin;
    private Rigidbody heldRb;

    void Update()
    {
        // Trigger pressed: spawn and attach
        if (heldPumpkin == null && OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch))
            SpawnAndAttach();

        // Trigger released: release pumpkin
        if (heldPumpkin != null && OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch))
            ReleasePumpkin();
    }

    void SpawnAndAttach()
    {
        if (pumpkinPrefab == null || controllerTransform == null)
            return;

        // Spawn position/rotation relative to controller
        Vector3 spawnPos = controllerTransform.position + controllerTransform.forward * spawnOffset;
        Quaternion spawnRot = controllerTransform.rotation;

        // Instantiate and parent to controller
        heldPumpkin = Instantiate(pumpkinPrefab, spawnPos, spawnRot, controllerTransform);

        heldRb = heldPumpkin.GetComponent<Rigidbody>();
        if (heldRb != null)
        {
            heldRb.isKinematic = true;
            heldRb.linearVelocity = Vector3.zero;
            heldRb.angularVelocity = Vector3.zero;
        }
    }

    void ReleasePumpkin()
    {
        if (heldPumpkin == null || heldRb == null) return;

        // Get controller velocities in world space
        Vector3 worldVel = trackingSpace.TransformVector(OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch));
        Vector3 worldAngVel = trackingSpace.TransformVector(OVRInput.GetLocalControllerAngularVelocity(OVRInput.Controller.RTouch));

        // Detach and re-enable physics
        heldPumpkin.transform.SetParent(null);
        heldRb.isKinematic = false;
        heldRb.linearVelocity = worldVel;
        heldRb.angularVelocity = worldAngVel;

        heldPumpkin = null;
        heldRb = null;
    }
}

