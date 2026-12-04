using UnityEngine;

public class ProjectileAddon : MonoBehaviour
{
    private Rigidbody rb;

    private bool targetHit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // make sure to stick to the first target you hit
        if (targetHit)
        {
            return;
        }
        else
        { 
            targetHit = true; 
        }

        // Projectile stick to surface
        rb.isKinematic = true;

        // Projectile moves with target
        transform.SetParent(collision.transform);
    }

}
