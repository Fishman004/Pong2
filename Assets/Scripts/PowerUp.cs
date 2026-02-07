using UnityEngine;
using System.Collections;

public class PowerUp : MonoBehaviour
{
    public enum Type { SpeedBoost, PaddleGrow }
    public Type powerUpType;

    public float duration = 5f;

    [Header("Speed Boost Settings")]
    public float speedMultiplier = 1.5f;

    [Header("Paddle Grow Settings")]
    public float paddleHeightMultiplier = 1.5f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm == null) return;

        gm.ApplyPowerUp(powerUpType, duration, speedMultiplier, paddleHeightMultiplier);
        Destroy(gameObject);
    }
}
