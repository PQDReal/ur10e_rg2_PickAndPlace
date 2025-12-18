using UnityEngine;

public class GripperAttachment : MonoBehaviour
{
    [Header("Where the object will be held")]
    public Transform graspPoint;              // empty GameObject between fingers

    [Header("What can be picked")]
    public string grabbableTag = "Grabbale"; // tag on pickable objects

    Rigidbody heldBody;

    void OnTriggerEnter(Collider other)
    {
        // only detect candidates while nothing is held
        if (heldBody != null) return;

        if (other.attachedRigidbody != null &&
            other.CompareTag(grabbableTag))
        {
            // remember the body we can grab when fingers close
            heldBody = other.attachedRigidbody;
        }
    }

    public void Grab()
    {
        if (heldBody == null) return;

        // snap into place and disable free physics
        heldBody.transform.SetParent(graspPoint, worldPositionStays: false);
        heldBody.isKinematic = true;
        heldBody.useGravity = false;
    }

    public void Release()
    {
        if (heldBody == null) return;

        // drop it back to the world
        heldBody.transform.SetParent(null);
        heldBody.isKinematic = false;
        heldBody.useGravity = true;

        heldBody = null;
    }
}

