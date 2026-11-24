using UnityEngine;
using UnityEngine.InputSystem;

public class Controls : MonoBehaviour
{
    // Variables and Classes
    public float speed = 4f;
    public float downhillSpeed = 6f;
    public float pushOffVelocity = 6f;
    public float pushFriction = 4f;
    private float currentPushSpeed = 0f;
    public float sideSpeedAdd = 2f;

    public bool inputEnabled = true;
    private Rigidbody2D rb;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    // Update is called once per frame
    void Update()
    {
        if (inputEnabled == false)
        {
            rb.linearVelocity = new Vector2(0, 0);
            return;
        }

        bool isPushing = false;

        // Get value of horizontal input
        float xInput = 0;
        float yInput = 0;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                xInput += speed + sideSpeedAdd;
            }
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                xInput -= speed + sideSpeedAdd;
            }
            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
            {
                yInput += speed;
            }
            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
            {
                currentPushSpeed = pushOffVelocity;
                isPushing = true;
            }
        }

        if(currentPushSpeed > 0)
        {
            currentPushSpeed -= pushFriction * Time.deltaTime;
        }

        animator.SetBool("Pushing", isPushing);
        // Transition animator animations based on Speed condition and xInput absolute value
        rb.linearVelocity = new Vector2(xInput, yInput - downhillSpeed - currentPushSpeed);
    }
}