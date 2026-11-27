// Asg 1 Task 1 | CET2000
using UnityEngine;

public class TractorAgent : MonoBehaviour
{
    private Rigidbody rb;
    public float maxSPeed = 6f;
    public float steerForce = 12f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Act(Think());
    }

    Vector3 Think()
    {
        return Vector3.forward * maxSPeed;
    }

    void Act(Vector3 steering)
    {
        // add force & speed cap & face move dir
        rb.AddForce(Vector3.ClampMagnitude(steering, steerForce), ForceMode.Acceleration);

        if (rb.linearVelocity.magnitude > maxSPeed)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSPeed);
        }

        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.forward = rb.linearVelocity.normalized;
        }
    }
}