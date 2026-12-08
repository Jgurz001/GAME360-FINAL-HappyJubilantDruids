using UnityEngine;

public class Dashing : MonoBehaviour
{

    [Header("References")]
    public Transform orientation;
    public Transform playerCam;
    private Rigidbody rb;
    private PlayerController pm;


    [Header("Dashing")]
    public float dashForce;
    public float dashUpwardForce;
    public float dashDuration;

    [Header("Cooldown")]
    public float dashCd;
    private float dashCdTimer;

    [Header("Input")]
    public KeyCode dashKey = KeyCode.E;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody>(); 
        pm = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Don't read dash input while the game is paused.
        if (Time.timeScale == 0f) return;

        dashCdTimer -= Time.deltaTime;

        if (Input.GetKeyDown(dashKey) && dashCdTimer <= 0f && !pm.isDashing)
            Dash();
    }
    private void Dash()
    {
        // Use where the camera is looking, without aiming into the sky or floor.
        Vector3 direction = Vector3.ProjectOnPlane(playerCam.forward, Vector3.up);
        if (direction.sqrMagnitude < 0.0001f) return;

        pm.isDashing = true;
        dashCdTimer = dashCd;

        Vector3 forceToApply =
            direction.normalized * dashForce + Vector3.up * dashUpwardForce;

        rb.AddForce(forceToApply, ForceMode.Impulse);

        // Give normal movement control again when the dash ends.
        Invoke(nameof(ResetDash), dashDuration);
    }

    private void ResetDash() 
    {
        pm.isDashing = false;
    }


}
