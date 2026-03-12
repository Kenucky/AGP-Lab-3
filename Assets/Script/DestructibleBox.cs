using UnityEngine;

public class DestructibleBox : MonoBehaviour
{
    public float destroyForceThreshold = 5f;  
    public GameObject breakParticle;           

    private void OnCollisionEnter(Collision collision)
    {
        float impactForce = collision.impulse.magnitude;

        if (impactForce > destroyForceThreshold)
        {
            if (breakParticle != null)
                Instantiate(breakParticle, transform.position, Quaternion.identity);

            Destroy(gameObject); 
        }
    }
}