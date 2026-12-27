using UnityEngine;

public class AircraftMover : MonoBehaviour
{
    public float moveSpeed = 4f;
    public float turnSpeed = 30f;
    public float acceleration = 2f;

    private float currentSpeed = 0f;
    private bool moving = false;

    void Update()
    {
        HandleInput();
        MoveAircraft();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            moving = true;
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            moving = false;
        }
    }

    void MoveAircraft()
    {
        float targetSpeed = moving ? moveSpeed : 0f;

        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            acceleration * Time.deltaTime
        );

        if (currentSpeed > 0.01f)
        {
            if (Input.GetKey(KeyCode.A))
            {
                transform.Rotate(
                    Vector3.up,
                    -turnSpeed * Time.deltaTime
                );
            }

            if (Input.GetKey(KeyCode.D))
            {
                transform.Rotate(
                    Vector3.up,
                    turnSpeed * Time.deltaTime
                );
            }
        }

        transform.Translate(
            Vector3.forward * currentSpeed * Time.deltaTime
        );
    }
}