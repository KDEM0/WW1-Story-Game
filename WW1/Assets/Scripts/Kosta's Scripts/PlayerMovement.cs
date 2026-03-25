using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float moveSpeed = 10f;
    private float rotationSpeed = 1080f;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private bool isGrounded;
    private float jumpForce = 5f;
    private Rigidbody rb;
    public Transform cameraPivot;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!isGrounded)
        {
            if (Physics.Raycast(transform.position, -Vector3.up, 1f))
            {
                isGrounded = true;
            }
        }
    }

    void FixedUpdate()
    {


        Look();
        Walk();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    private void Walk()
    {
        //float h allows you to move horizontaly, which means you can move left and right
        //float v allows you to move vertically, which means you can move 
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        //h * transform right allows you to move left or right based on your input and v * transform.forward is the same but with forward and backward
        //.normalized Ensures that diagonal movement is not faster than pure horizontal or vertical movement
        Vector3 moveVector = (h * transform.right + v * transform.forward).normalized;
        rb.MovePosition(transform.position + moveVector * moveSpeed * Time.deltaTime);
    }

    private void Jump()
    {
        if (isGrounded)
        {
            //ForceMode.Impulse adds an instant force impulse to the player(Rigidbody), using its mass
            rb.AddForce((transform.up * jumpForce), ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void Look()
    {
        //Locks cursor so you you look around without seeing it float everywhere
        Cursor.lockState = CursorLockMode.Locked;
        //gets the input of mouse X (left and right) and mouse y (up and down)
        Vector2 mouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        //rotation left and right
        xRotation += mouseInput.x * rotationSpeed * Time.deltaTime;
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, xRotation, transform.eulerAngles.z);

        //rotation up and down
        yRotation -= mouseInput.y * rotationSpeed * Time.deltaTime;
        // makes it so you cant look up/down and keep going, mathf.clamp gives a max and min range
        yRotation = Mathf.Clamp(yRotation, -90f, 90f);
        //quaternion represents rotations and Euler returns xyz degrees to xyz axis
        cameraPivot.localRotation = Quaternion.Euler(yRotation, 0f, 0f);
    }
}