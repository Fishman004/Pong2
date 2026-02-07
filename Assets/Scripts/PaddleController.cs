using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController_NewInput : MonoBehaviour
{
    [Header("Keys")]
    public Key upKey = Key.W;
    public Key downKey = Key.S;

    [Header("Movement")]
    public float speed = 10f;
    public float yLimit = 4.2f;

    void Update()
    {
        float dir = 0f;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb[upKey].isPressed) dir += 1f;
        if (kb[downKey].isPressed) dir -= 1f;

        Vector3 pos = transform.position;
        pos.y += dir * speed * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y, -yLimit, yLimit);
        transform.position = pos;
    }
}
