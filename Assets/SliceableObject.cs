using UnityEngine;
using EzySlice;

public class SliceableObject : MonoBehaviour
{
    public Material crossSectionMaterial; // color of the cut surface

    public void Slice(Vector3 planePosition, Vector3 planeNormal)
    {
        SlicedHull hull = gameObject.Slice(planePosition, planeNormal, crossSectionMaterial);

        if (hull != null)
        {
            GameObject upperHull = hull.CreateUpperHull(gameObject, crossSectionMaterial);
            GameObject lowerHull = hull.CreateLowerHull(gameObject, crossSectionMaterial);

            AddComponents(upperHull);
            AddComponents(lowerHull);

            Destroy(gameObject);
        }
    }

    private void AddComponents(GameObject obj)
    {
        obj.AddComponent<MeshCollider>().convex = true;
        obj.AddComponent<Rigidbody>();
        obj.transform.position = transform.position;
        obj.transform.rotation = transform.rotation;
    }
}
