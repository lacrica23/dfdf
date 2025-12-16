using UnityEngine;

public class Jump : MonoBehaviour
{
    private Rigidbody rb;
    private float jumpForce = 50.0f;
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            rb.linearVelocity = Vector3.up*jumpForce;
    }
}
