using UnityEngine;

public class KnifeSlicer : MonoBehaviour
{
    private void OnCollisionStay(Collision collision)
    {
        SliceableObject sliceable = collision.gameObject.GetComponent<SliceableObject>();
        if (sliceable != null)
        {
            Vector3 planePosition = transform.position;
            Vector3 planeNormal = transform.forward; // or up/right depending on your blade
            sliceable.Slice(planePosition, planeNormal);
        }
    }
}
