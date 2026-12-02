using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public Rigidbody rb;
    public Animator animator;
    public Vector3 InputKey;
    float Myfloat;
    float speed = 0.1f;
    public float rotationSpeed=15f;
    private bool isGrounded;
   
    public LayerMask groundLayer;
    public Transform sportyGrannyTransform;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rb = GetComponent<Rigidbody>();
        animator= GetComponentInChildren<Animator>();
    }
    public void Move()
    {

        float playerVerticalInput = Input.GetAxis("Vertical");
        float playerHorizontalInput = Input.GetAxis("Horizontal");

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;
        forward.y = 0;
        right.y = 0;
        forward = forward.normalized;
        right = right.normalized;


        Vector3 cameraMovement=(playerVerticalInput * forward + playerHorizontalInput *right)*speed;
        transform.Translate(cameraMovement, Space.World);
       
        Quaternion targetRotation= Quaternion.LookRotation(forward, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        bool isMoving = (Mathf.Abs(playerVerticalInput) > 0.1f || Mathf.Abs(playerHorizontalInput) > 0.1f);
        animator.SetBool("IsMoving", isMoving);

    }

   

    void Update()
    {
       
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        }
        animator.SetBool("IsGrounded", isGrounded);

        if (isGrounded)
        {
            animator.SetBool("IsJumping", false);
            animator.SetBool("IsFalling", false);
        }
        else
        {
            if (rb.linearVelocity.y > 0.1f)
            {
                animator.SetBool("IsJumping", true);
                animator.SetBool("IsFalling", false);
            }
            else
            {
                animator.SetBool("IsJumping", false);
                animator.SetBool("IsFalling", true);
            }
        }

    }
    private void FixedUpdate()
    {
     
        Move();
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.2f, groundLayer);
    }
    void LateUpdate()
    {
        if (sportyGrannyTransform != null)
        {
            sportyGrannyTransform.localPosition = new Vector3(0, -1, 0);
        }
    }

}