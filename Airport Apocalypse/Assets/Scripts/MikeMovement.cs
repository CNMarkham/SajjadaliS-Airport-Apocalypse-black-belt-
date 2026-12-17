using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MikeMovement : MonoBehaviour
{
    public float mobility;
    public float maxSpeed;
    public float JumpHeight;
    public bool grounded;
    public Rigidbody rb;
    public float MikeMaxHP;
    public float MikeHP;s

    public Looking camControls;


    // Start is called before the first frame update
    void Start()
    {
        MikeHP = MikeMaxHP;
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector3(0f, rb.velocity.y ,0f);
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            // solving gamebreaking launches
            rb.velocity = (transform.forward * mobility) + rb.velocity;
        }

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            rb.velocity = (transform.forward * -mobility) + rb.velocity;
        }

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            rb.velocity = (transform.right * -mobility) + rb.velocity;
        }

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            rb.velocity = (transform.right * mobility) + rb.velocity;
        }

        Vector3 flatVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if(flatVelocity.magnitude > maxSpeed)
        {
            Vector3 clampedVelocity = flatVelocity.normalized * maxSpeed;
            rb.velocity = new Vector3(clampedVelocity.x, rb.velocity.y, clampedVelocity.z);
        }

        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.AddForce(Vector3.up * JumpHeight, ForceMode.Impulse);
            //rb.velocity = new Vector3(rb.velocity.x, JumpHeight, rb.velocity.z);
            grounded = false;
        }
    }
    private void LateUpdate()
    {
        float mouseX = Input.GetAxis("Mouse X") * camControls.mouseSensitivity * Time.deltaTime;

        // Calculate pitch (up/down) and yaw (left/right)
        camControls.yRotation += mouseX;

        transform.localRotation = Quaternion.Euler(0f, camControls.yRotation, 0f);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Structure"))
        {
            grounded = true;
        }
    }


}
