using UnityEditor;
using UnityEngine;

public class Throwing : MonoBehaviour
{
    [Header("References")]
    public Transform cam;
    public Transform attackPoint;
    public GameObject objectToThrow;

    [Header("Settings")]
    public int totalThrows;
    public float throwCooldown;

    [Header("Throwing")]
    public KeyCode throwKey = KeyCode.Mouse0;
    public float throwForce;
    public float throwUpwardForce;

    bool readyToThrow;


    [SerializeField, Min(1)] private int poolSize = 24;
    private GameObject[] projectilePool;
    private int nextProjectile;

    [SerializeField] private LayerMask throwAimMask;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip throwSound;

    private void Awake()
    {
        // Make all balls once instead of one per throw
        projectilePool = new GameObject[Mathf.Max(1, poolSize)];

        for (int i = 0; i < projectilePool.Length; i++) 
        {
            projectilePool[i] = Instantiate(objectToThrow);

            // Hidden until player throws the ball
            projectilePool[i].SetActive(false);
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        readyToThrow = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f) { return; }
        if (Input.GetKeyDown(throwKey) && readyToThrow)
        {
            Throw();
        }
    }

    private void Throw()
    {
        readyToThrow = false;

        // Reuse the next ball and then go back to the first when at end
        GameObject projectile = projectilePool[nextProjectile];
        nextProjectile = (nextProjectile + 1) % projectilePool.Length;

        // Thurn off in event it is still in flight from earlier throw
        projectile.SetActive(false);
        projectile.transform.SetPositionAndRotation(attackPoint.position, cam.rotation);
        projectile.SetActive(true); // run the addon scripts OnEnable and reset timer

        // clear any movement from previous throw 
        Rigidbody projectileRb = projectile.GetComponent<Rigidbody>();
        projectileRb.linearVelocity = Vector3.zero;
        projectileRb.angularVelocity = Vector3.zero;


        //Calculate direction, if camera does not hit anything then throw straight ahead
        Vector3 forceDirection = cam.transform.forward;

        RaycastHit hit;

        // IF something is hit then aim from the throw point toward that hit
        if (Physics.Raycast(cam.position, cam.forward, out hit, 500f, throwAimMask, QueryTriggerInteraction.Ignore))
        {
            forceDirection = (hit.point - attackPoint.position).normalized;
        }

        // add force
        Vector3 forceToAdd = forceDirection * throwForce + transform.up * throwUpwardForce;

        projectileRb.AddForce(forceToAdd, ForceMode.Impulse);
        if (sfxSource != null && throwSound != null)
        {
            sfxSource.PlayOneShot(throwSound);
        }

        // Implement throwCooldown
        Invoke(nameof(ResetThrow), throwCooldown);
    }

    private void ResetThrow()
    {
        readyToThrow = true;
    }
}