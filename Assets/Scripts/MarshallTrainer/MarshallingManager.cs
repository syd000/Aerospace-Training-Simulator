
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MarshallingManager : MonoBehaviour
{
    public Transform aircraft;
    public Transform target;
    public AircraftMover mover;

    public TMP_Text distanceText;
    public TMP_Text offsetText;
    public TMP_Text headingText;
    public TMP_Text statusText;
    public TMP_Text messageText;

    public Button actionButton;
    public TMP_Text actionButtonText;

    public float startDistanceMin = 8f;
    public float startDistanceMax = 14f;
    public float startOffset = 5f;
    public float startAngle = 35f;

    private bool evaluated;

    void Start()
    {
        NewScenario();
    }

    void Update()
    {
        if (evaluated) return;

        Vector3 difference = aircraft.position - target.position;

        float distance = Vector3.Distance(aircraft.position, target.position);
        float offset = Mathf.Abs(Vector3.Dot(difference, target.right));
        float heading = Vector3.Angle(aircraft.forward, target.forward);

        distanceText.text = $"Distance: {distance:F1} m";
        offsetText.text = $"Lateral Offset: {offset:F1} m";
        headingText.text = $"Heading Error: {heading:F1}°";
    }

    public void EvaluateParking()
    {
        if (evaluated) return;

        evaluated = true;
        mover.ResetMovement();

        Vector3 difference = aircraft.position - target.position;

        float distance = Vector3.Distance(aircraft.position, target.position);
        float offset = Mathf.Abs(Vector3.Dot(difference, target.right));
        float heading = Vector3.Angle(aircraft.forward, target.forward);

        int score = 0;

        if (distance <= 2f) score += 40;
        if (offset <= 1f) score += 30;
        if (heading <= 10f) score += 30;

        bool success = distance <= 2f && offset <= 1f && heading <= 10f;

        statusText.text = success ? "PARKING SUCCESSFUL" : "PARKING NEEDS IMPROVEMENT";

        messageText.text =
            $"Score: {score}/100\n\n" +
            $"Distance from target: {distance:F1} m\n" +
            $"Lateral offset: {offset:F1} m\n" +
            $"Heading error: {heading:F1}°\n\n" +
            (success
                ? "Excellent! You parked accurately."
                : "Try again and improve your parking alignment.");

        actionButtonText.text = "RETRY";
    }

    public void NewScenario()
    {
        evaluated = false;
        mover.ResetMovement();

        float z = -Random.Range(startDistanceMin, startDistanceMax);
        float x = Random.Range(-startOffset, startOffset);
        float angle = Random.Range(-startAngle, startAngle);

        aircraft.position = target.position + new Vector3(x, 0f, z);
        aircraft.rotation = Quaternion.Euler(0f, angle, 0f);

        distanceText.text = "Distance: -- m";
        offsetText.text = "Lateral Offset: -- m";
        headingText.text = "Heading Error: --°";

        statusText.text = "READY TO MARSHAL";
        messageText.text = "Guide the aircraft to its parking position.";

        actionButtonText.text = "EVALUATE";
    }

    public void OnActionButton()
    {
        if (evaluated)
            NewScenario();
        else
            EvaluateParking();
    }
}
