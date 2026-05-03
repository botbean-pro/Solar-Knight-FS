using UnityEngine;

public class CarryObject : MonoBehaviour
{
    private bool pickedUp = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (pickedUp) return;

        if (other.CompareTag("Player"))
        {
            pickedUp = true;

            // Make the object a child of the player
            transform.SetParent(other.transform);

            // Optional: snap to player
            transform.localPosition = new Vector3(0.5f, 0.5f, 0);

            // Disable physics so it doesn't fall
            if (TryGetComponent<Rigidbody2D>(out var rb))
                rb.simulated = false;

            if (TryGetComponent<Collider2D>(out var col))
                col.enabled = false;
        }
    }
}
