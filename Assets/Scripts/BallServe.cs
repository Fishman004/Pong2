using UnityEngine;

public class BallServe : MonoBehaviour
{
    public float startSpeed = 6f;

    private Rigidbody rb;
    private BallBounce bounce;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bounce = GetComponent<BallBounce>();
    }

    void Start()
    {
        Serve(Random.value < 0.5f ? 1 : -1);
    }

    public void Serve(int direction)
    {
        transform.position = Vector3.zero;

        if (bounce != null) bounce.SetSpeed(startSpeed);

        float y = Random.Range(-0.3f, 0.3f);
        Vector3 dir = new Vector3(direction, y, 0f).normalized;

        rb.linearVelocity = dir * startSpeed;
    }
}
