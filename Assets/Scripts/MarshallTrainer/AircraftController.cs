using UnityEngine;

public class AircraftController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;
    public float slowSpeed = 1.5f;
    public float turnSpeed = 30f;
    public float acceleration = 2f;

    private float currentSpeed;
    private float desiredSpeed;
    private int turnDirection;

    private Vector3 startPosition;
    private Quaternion startRotation;

    // Save the aircraft's original position and rotation.
    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    // Smoothly accelerate, rotate and move the aircraft.
    void Update()
    {
        currentSpeed = Mathf.MoveTowards(
            currentSpeed, desiredSpeed,
            acceleration * Time.deltaTime
        );

        if (currentSpeed > 0.01f)
        {
            transform.Rotate(
                Vector3.up,
                turnDirection * turnSpeed * Time.deltaTime
            );
        }

        transform.Translate(
            Vector3.forward * currentSpeed * Time.deltaTime
        );
    }

    // Move forward without turning.
    public void MoveStraight()
    {
        desiredSpeed = moveSpeed;
        turnDirection = 0;
    }

    // Move forward while turning left.
    public void TurnLeft()
    {
        desiredSpeed = moveSpeed;
        turnDirection = -1;
    }

    // Move forward while turning right.
    public void TurnRight()
    {
        desiredSpeed = moveSpeed;
        turnDirection = 1;
    }

    // Reduce speed without turning.
    public void SlowDown()
    {
        desiredSpeed = slowSpeed;
        turnDirection = 0;
    }

    // Gradually bring the aircraft to a stop.
    public void NormalStop()
    {
        desiredSpeed = 0f;
        turnDirection = 0;
    }

    // Immediately stop all movement.
    public void EmergencyStop()
    {
        desiredSpeed = 0f;
        currentSpeed = 0f;
        turnDirection = 0;
    }

    // Restore the aircraft to its original position.
    public void ResetAircraft()
    {
        EmergencyStop();

        transform.SetPositionAndRotation(
            startPosition, startRotation
        );
    }

    // Place the aircraft at a specified starting position and heading.
    public void SetSpawn(Vector3 position, Quaternion rotation)
    {
        EmergencyStop();
        transform.SetPositionAndRotation(position, rotation);
    }

    // Check whether the aircraft has stopped.
    public bool IsStopped()
    {
        return currentSpeed <= 0.01f;
    }
}