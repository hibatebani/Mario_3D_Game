using UnityEngine;
using UnityEngine.InputSystem;

public class playerBehavior : MonoBehaviour
{
    public Rigidbody rb;

    public float runSpeed = 8f;
    public float acceleration = 50f;
    public float deceleration = 15f;
    public float airControl = 0.25f;
    public float jumpForce = 12f;
    public float sprintMultiplier = 1000f; // 1.6f;

    private gameManager gm;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        gm = FindFirstObjectByType<gameManager>();
    }

    void Update()
    {
        if (!gm.gameStarted) return;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            //for sound 
             AudioManager.instance.PlaySFX(AudioManager.instance.jump);
        }
    }

    void FixedUpdate()
    {
        if (!gm.gameStarted) return;

        Vector3 inputDir = Vector3.zero;

        if (Keyboard.current != null)
        {
           if (Keyboard.current.upArrowKey.isPressed)
               inputDir += transform.forward;

        if (Keyboard.current.leftArrowKey.isPressed)
                inputDir += Vector3.left;

        if (Keyboard.current.rightArrowKey.isPressed)
                inputDir += Vector3.right;
 
        }

       
        if (inputDir.sqrMagnitude > 0f)
            inputDir = inputDir.normalized;

       
        float speed = runSpeed;

        if (Keyboard.current != null &&
            Keyboard.current.leftShiftKey.isPressed)
        {
            speed *= sprintMultiplier;
        }

        float controlMultiplier = isGrounded ? 1f : airControl;
        Vector3 targetVelocity = inputDir * speed;

        Vector3 newVelocity;

        if (inputDir.sqrMagnitude > 0f)
        {
            // --- SERPENT CONSTRAINT LOGIC ---
            // Predict next position
            Vector3 nextPos = rb.position + targetVelocity * Time.fixedDeltaTime;
            // Check if there is ground below that position. 
            // We cast from a bit higher up (e.g., +1 unit) downwards.
            // Adjust the layer mask if your road is on a specific layer (defaulting to Everything for now)
            
            bool safeToWalk = Physics.Raycast(nextPos + Vector3.up * 1f, Vector3.down, 5f);
            
            // Debugging (optional, remove later)
            //Debug.DrawRay(nextPos + Vector3.up * 1f, Vector3.down * 5f, safeToWalk ? Color.green : Color.red);

            if (safeToWalk)
            {
                newVelocity = Vector3.MoveTowards(
                    rb.linearVelocity,
                    targetVelocity,
                    acceleration * controlMultiplier * Time.fixedDeltaTime
                );
            }
            else
            {
               
                 newVelocity = Vector3.MoveTowards(
                    rb.linearVelocity,
                    Vector3.zero, // Stop
                    deceleration * Time.fixedDeltaTime
                );
            }
            // --------------------------------
        }
        else
        {
            newVelocity = Vector3.MoveTowards(
                rb.linearVelocity,
                new Vector3(0f, rb.linearVelocity.y, 0f),
                deceleration * Time.fixedDeltaTime
            );
        }

        rb.linearVelocity = new Vector3(
            newVelocity.x,
            rb.linearVelocity.y,
            newVelocity.z
        );
    }
    

    void OnCollisionStay(Collision col)
    {
        isGrounded = true;
    }

    void OnCollisionExit(Collision col)
    {
        isGrounded = false;
    }
}
