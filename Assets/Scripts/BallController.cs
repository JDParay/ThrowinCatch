using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Bounce Settings")]
    public float minSpeed = 10f;
    public float speedBoost = 1.02f;
    private bool caught = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void OnCollisionEnter(Collision collision)
    {
        Vector3 vel = rb.velocity;

        if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Wall"))
        {
            vel *= speedBoost;

            if (vel.magnitude < minSpeed)
                vel = vel.normalized * minSpeed;

            rb.velocity = vel;
        }
    }

private void OnTriggerEnter(Collider other)
    {
        if (caught) return;

        if (other.CompareTag("PlayerHand"))
        {
            caught = true;

            GameManager.instance.AddScore(1);

            FindObjectOfType<HandSkills>().SpawnBall();

            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible()
    {
        if (!caught)
        {
            GameManager.instance.LoseLife();
            Destroy(gameObject);
            FindObjectOfType<HandSkills>().SpawnBall();
        }
    }
}
