
using UnityEngine;

public class AircraftMover : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float turnSpeed = 30f;
    public float acceleration = 2f;

    private float currentSpeed;
    private bool moving, buttonLeft, buttonRight;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) StartMoving();
        if (Input.GetKeyDown(KeyCode.S)) StopMoving();

        bool left = buttonLeft || Input.GetKey(KeyCode.A);
        bool right = buttonRight || Input.GetKey(KeyCode.D);

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            moving ? moveSpeed : 0f,
            acceleration * Time.deltaTime
        );

        if (currentSpeed > 0.01f)
        {
            if (left && !right)
                transform.Rotate(Vector3.up, -turnSpeed * Time.deltaTime);

            if (right && !left)
                transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime);
        }

        transform.Translate(
            Vector3.forward * currentSpeed * Time.deltaTime
        );
    }

    public void StartMoving() => moving = true;
    public void StopMoving() => moving = false;

    public void SetLeft(bool pressed) => buttonLeft = pressed;
    public void SetRight(bool pressed) => buttonRight = pressed;

    public void ResetMovement()
    {
        moving = false;
        currentSpeed = 0f;
        buttonLeft = false;
        buttonRight = false;
    }
}
