using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public Transform leftPaddle;
    public Transform rightPaddle;

    public BallServe ballServe;
    public int winScore = 11;
    public TMP_Text scoreText;
    [Header("Score Text FX")]
    public Color flashColor = Color.yellow;
    public float flashDuration = 0.2f;
    private Color originalColor;

    private int leftScore = 0;
    private int rightScore = 0;
    private bool gameOver = false;

    void Start()
    {
        if (scoreText != null)
            originalColor = scoreText.color;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"{leftScore}   {rightScore}";

    }
    IEnumerator FlashScoreColor()
    {
        if (scoreText == null) yield break;

        scoreText.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        scoreText.color = originalColor;
    }
    public void ApplyPowerUp(PowerUp.Type type, float duration, float speedMult, float paddleMult)
    {
        StartCoroutine(ApplyPowerUpRoutine(type, duration, speedMult, paddleMult));
    }
    IEnumerator ApplyPowerUpRoutine(PowerUp.Type type, float duration, float speedMult, float paddleMult)
    {
        if (type == PowerUp.Type.SpeedBoost)
        {
            Rigidbody rb = ballServe.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity *= speedMult;
            }

            yield return new WaitForSeconds(duration);

            if (rb != null)
            {
                rb.linearVelocity /= speedMult;
            }
        }
        else if (type == PowerUp.Type.PaddleGrow)
        {
            Vector3 leftOriginal = leftPaddle.localScale;
            Vector3 rightOriginal = rightPaddle.localScale;

            leftPaddle.localScale = new Vector3(leftOriginal.x, leftOriginal.y * paddleMult, leftOriginal.z);
            rightPaddle.localScale = new Vector3(rightOriginal.x, rightOriginal.y * paddleMult, rightOriginal.z);

            yield return new WaitForSeconds(duration);

            leftPaddle.localScale = leftOriginal;
            rightPaddle.localScale = rightOriginal;
        }
    }
    public void RightScored()
    {
        if (gameOver) return;

        rightScore++;
        Debug.Log($"Score: Left {leftScore} - Right {rightScore}");
        UpdateScoreUI();
        StartCoroutine(FlashScoreColor());

        if (rightScore >= winScore)
        {
            StartCoroutine(GameOver("Right Wins!"));
            return;
        }

        ballServe.Serve(-1);
    }

    public void LeftScored()
    {
        if (gameOver) return;

        leftScore++;
        Debug.Log($"Score: Left {leftScore} - Right {rightScore}");
        UpdateScoreUI();
        StartCoroutine(FlashScoreColor());

        if (leftScore >= winScore)
        {
            StartCoroutine(GameOver("Left Wins!"));
            return;
        }

        ballServe.Serve(1);
    }

    IEnumerator GameOver(string message)
    {
        gameOver = true;

        var rb = ballServe.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;

        if (scoreText != null)
            scoreText.text = message;

        yield return new WaitForSeconds(2f);
        Debug.Log("Quitting game");
        Application.Quit();
    }
}
