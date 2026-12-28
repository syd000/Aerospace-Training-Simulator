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

    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            desiredSpeed,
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

    public void MoveStraight()
    {
        desiredSpeed = moveSpeed;
        turnDirection = 0;
    }

    public void TurnLeft()
    {
        desiredSpeed = moveSpeed;
        turnDirection = -1;
    }

    public void TurnRight()
    {
        desiredSpeed = moveSpeed;
        turnDirection = 1;
    }

    public void SlowDown()
    {
        desiredSpeed = slowSpeed;
        turnDirection = 0;
    }

    public void NormalStop()
    {
        desiredSpeed = 0f;
        turnDirection = 0;
    }

    public void EmergencyStop()
    {
        desiredSpeed = 0f;
        currentSpeed = 0f;
        turnDirection = 0;
    }

    public void ResetAircraft()
    {
        EmergencyStop();

        transform.SetPositionAndRotation(
            startPosition,
            startRotation
        );
    }

    public bool IsStopped()
    {
        return currentSpeed <= 0.01f;
    }
}