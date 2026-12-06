using UnityEngine;

public class ProjectileAddon : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    [SerializeField] private float ballDisappear = 5f;

    private float expiresAt;
    private bool spent;



    private void OnEnable()
    {
        //Reset every time the pool reuses the ball
        spent = false;
        expiresAt = Time.time + ballDisappear;
    }


    public void Update()
    {
        //Put ball back within the pool if it doesnt hit
        if (Time.time >= expiresAt)
        {
            gameObject.SetActive(false);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        // Stop throw from dealing damage two times
        if (spent || !isActiveAndEnabled) { return; }
        spent = true;

        // Enemy script 
        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();

        // Damage enemies but not walls and floors because what does that makes sense
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        //Hide ball without destroying so it can be thrown again
        gameObject.SetActive(false);   
    }

}
