using UnityEngine;

public class GrabbableObject : MonoBehaviour
{
    public bool isGrabbed = false;

    public void OnGrab()
    {
        isGrabbed = true;
    }

    public void OnDrop()
    {
        isGrabbed = false;
        transform.SetParent(null);
    }
}