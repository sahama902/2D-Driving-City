
using UnityEngine;
using UnityEngine.InputSystem;

public class CourierCarMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float turnSpeed = 150f;

    void Update()
    {
        Keyboard k = Keyboard.current;

        if (k == null)
            return;

        float drive = 0f;
        float steer = 0f;

        if (k.wKey.isPressed)
            drive = 1f;

        if (k.sKey.isPressed)
            drive = -1f;

        if (k.aKey.isPressed)
            steer = 1f;

        if (k.dKey.isPressed)
            steer = -1f;

        transform.Rotate(0f, 0f, steer * turnSpeed * Time.deltaTime);

        transform.Translate(
            Vector3.up * drive * moveSpeed * Time.deltaTime,
            Space.Self
        );

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, -14.2f, 14.2f);
        position.y = Mathf.Clamp(position.y, -10f, 10f);

        transform.position = position;
    }
}
