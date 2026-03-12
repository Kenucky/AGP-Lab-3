using UnityEngine;

public class RaycastPusher : MonoBehaviour
{
    public float pushForce = 10f;
    public float rayLength = 8f;
    public KeyCode fireKey = KeyCode.Space;

    void Update()
    {
        if (Input.GetKeyDown(fireKey))
        {
            FireRay();
        }
    }

    void FireRay()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, rayLength))
        {
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(transform.forward * pushForce, ForceMode.Impulse);
                Debug.Log("Pushed: " + hit.collider.name);
            }
        }
    }
}