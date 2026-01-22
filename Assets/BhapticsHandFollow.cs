using UnityEngine;

public class BhapticsHandFollow : MonoBehaviour
{
    public Transform LeftHandAnchor; // assign LeftHandAnchor here

    void LateUpdate()
    {
        if (LeftHandAnchor == null) return;

        transform.position = LeftHandAnchor.position;
        transform.rotation = LeftHandAnchor.rotation;
    }
}
