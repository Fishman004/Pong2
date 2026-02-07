using UnityEngine;

public class BallBounce : MonoBehaviour
{
    public float speedIncreasePerHit = 0.5f;
    public float maxBounceAngle = 60f;
    [Header("SFX")]
    public AudioClip paddleHitClip;
    public float basePitch = 1f;
    public float pitchPerSpeed = 0.03f;
    public float minPitch = 0.8f;
    public float maxPitch = 1.6f;
    Rigidbody rb;
    private AudioSource audioSource;
    float currentSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    public void SetSpeed(float s)
    {
        currentSpeed = s;
    }

    void OnCollisionEnter(Collision col)
    {
        if (!col.gameObject.CompareTag("Paddle"))
            return;
        PlayPaddleHitSfx();
        float paddleY = col.transform.position.y;
        float ballY = transform.position.y;
        float halfHeight = col.collider.bounds.extents.y;
        float t = Mathf.Clamp((ballY - paddleY) / halfHeight, -1f, 1f);
        float angle = t * maxBounceAngle * Mathf.Deg2Rad;
        float xDir = transform.position.x < 0 ? 1f : -1f;
        Vector3 newDir = new Vector3(xDir * Mathf.Cos(angle), Mathf.Sin(angle), 0f).normalized;
        currentSpeed += speedIncreasePerHit;
        rb.linearVelocity = newDir * currentSpeed;
    }
    void PlayPaddleHitSfx()
    {
        if (audioSource == null || paddleHitClip == null) return;
        float speed = rb.linearVelocity.magnitude;
        float pitch = basePitch + speed * pitchPerSpeed;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        audioSource.pitch = pitch;
        audioSource.PlayOneShot(paddleHitClip);
    }
}
