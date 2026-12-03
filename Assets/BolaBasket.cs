using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallStopper : MonoBehaviour
{
    private Rigidbody rb;

    [Tooltip("Kecepatan minimum sebelum bola dipaksa berhenti")]
    public float stopThreshold = 0.15f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Gunakan huruf 'l' kecil pada linearVelocity
        if (rb.linearVelocity.magnitude < stopThreshold && rb.angularVelocity.magnitude < stopThreshold)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}