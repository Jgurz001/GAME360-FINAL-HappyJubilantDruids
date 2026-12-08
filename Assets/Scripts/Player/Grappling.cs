using UnityEngine;



// PLEASE REFERENCE https://www.youtube.com/watch?v=TYzZsBl3OI0&t=61s
public class Grappling : MonoBehaviour
{
    [Header("References")]
    private PlayerController pm;
    public Transform cam;
    public Transform gunTip;
    public LayerMask whatIsGrappleable;
    public LineRenderer lr;

    [Header("Grappling")]
    public float maxGrappleDistance;
    public float grappleDelayTime;
    public float overshootYAxis;

    private Vector3 grapplePoint;

    [Header("Cooldown")]
    public float grapplingCd;
    private float grapplingCdTimer;

    [Header("Input")]
    public KeyCode grapplingKey = KeyCode.Mouse1;

    private bool grappling;
    private float ropeProgress;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip grappleSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pm = GetComponent<PlayerController>();
    }

    private void StartGrapple()
    {
        if (grapplingCdTimer > 0) return;
        // Play when the hook fires, whether it hits or misses.
        if (sfxSource != null && grappleSound != null)
        {
            sfxSource.PlayOneShot(grappleSound);
        }
        grappling = true;

        

        RaycastHit hit;
        if (Physics.Raycast(cam.position, cam.forward, out hit, maxGrappleDistance, whatIsGrappleable))
        {
            grapplePoint = hit.point;

            Invoke(nameof(ExecuteGrapple), grappleDelayTime);
        }
        else
        {
            grapplePoint = cam.position + cam.forward * maxGrappleDistance;

            Invoke(nameof(StopGrappling), grappleDelayTime);
        }
        ropeProgress = 0f;
        lr.positionCount = 2;
        lr.SetPosition(0, gunTip.position);
        lr.SetPosition(1, gunTip.position);

        lr.enabled = true;

    }

    private void ExecuteGrapple()
    {
       
        //
        Vector3 lowestPoint = new Vector3(transform.position.x, transform.position.y - 1f, transform.position.z);

        //
        float grapplePointRelativeYPos = grapplePoint.y - lowestPoint.y;
        float highestPointOnArc = grapplePointRelativeYPos + overshootYAxis;

        //
        if (grapplePointRelativeYPos < 0) highestPointOnArc = overshootYAxis;

        //
        pm.JumpToPosition(grapplePoint, highestPointOnArc);


        Invoke(nameof(StopGrappling), 3f);
    }

    public void StopGrappling()
    {
        
        pm.activeGrapple = false;

        grappling = false;

        grapplingCdTimer = grapplingCd;

        lr.enabled = false;
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(grapplingKey)) StartGrapple();

        if (grapplingCdTimer > 0)
            grapplingCdTimer -= Time.deltaTime; 
    }

    private void LateUpdate()
    {
        if (!grappling) return;

        // Extend the rop from the gun to the target over 0.12 seconds
        ropeProgress = Mathf.MoveTowards(ropeProgress, 1f, Time.deltaTime / 0.12f);

        // Keep the start attached to the gun as the player moves.
        Vector3 tip = gunTip.position;
        lr.SetPosition(0, tip);

        //Move the far end from the gun tip toward the hit point
        lr.SetPosition(1, Vector3.Lerp(tip, grapplePoint, ropeProgress));
    }
}
