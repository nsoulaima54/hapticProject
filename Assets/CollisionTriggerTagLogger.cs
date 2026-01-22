using UnityEngine;

public class CollisionTriggerTagLogger : MonoBehaviour
{
    // =======================
    // COLLISION EVENTS
    // =======================

    private void OnCollisionEnter(Collision collision)
    {
        LogEvent("Collision ENTER", collision.gameObject);
    }

    private void OnCollisionStay(Collision collision)
    {
        LogEvent("Collision STAY", collision.gameObject);
    }

    private void OnCollisionExit(Collision collision)
    {
        LogEvent("Collision EXIT", collision.gameObject);
    }

    // =======================
    // TRIGGER EVENTS
    // =======================

    private void OnTriggerEnter(Collider other)
    {
        LogEvent("Trigger ENTER", other.gameObject);
    }

    private void OnTriggerStay(Collider other)
    {
        LogEvent("Trigger STAY", other.gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        LogEvent("Trigger EXIT", other.gameObject);
    }

    // =======================
    // HELPER
    // =======================

    private void LogEvent(string eventType, GameObject other)
    {
        if (other.CompareTag("Hand"))
        {
            Debug.Log($"{eventType} mit HANDS");
        }
        else if (other.CompareTag("Suite"))
        {
            Debug.Log($"{eventType} mit SUITE");
        }
    }
}
