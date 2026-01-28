using UnityEngine;

public class MarioAnimator : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rb;
    private float maxSpeed = 8f; // Match your PlayerBehavior speed

    void Start()
    {
        animator = GetComponent<Animator>();
        // If animator is null, try to find it in children
        if (animator == null) animator = GetComponentInChildren<Animator>();

        // We assume this script is on the same object as the Rigidbody (the Player root)
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (animator == null || rb == null) return;

        // Get current horizontal speed (ignoring vertical jump speed)
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        float currentSpeed = horizontalVelocity.magnitude;

        // Calculate a 0 to 1 value for animation blending
        // 0 = Idle, 1 = Run
        float speedPercent = Mathf.Clamp01(currentSpeed / maxSpeed);

        // Send this to the Animator
        // Ensure you have a Float parameter named "Speed" in your Animator Controller!
        animator.SetFloat("Speed", speedPercent);

        // Optional: Jump
        // You can check if vertical velocity is positive and significant
        if (Mathf.Abs(rb.linearVelocity.y) > 0.1f)
        {
             animator.SetBool("IsinAir", true);
        }
        else
        {
             animator.SetBool("IsinAir", false);
        }
    }
}
