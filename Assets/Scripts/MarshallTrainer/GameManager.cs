using UnityEngine;
using TMPro;
using A = MarshallerController.ArmAction;

public class GameManager : MonoBehaviour
{
    public enum Phase
    {
        IdentifyGate,
        StartEngine,
        Taxiing,
        Parked,
        Completed
    }

    public enum Signal
    {
        Invalid,
        IdentifyGate,
        StartEngine,
        Straight,
        TurnLeft,
        TurnRight,
        SlowDown,
        NormalStop,
        EmergencyStop,
        CutEngines
    }

    [Header("References")]
    public AircraftController aircraft;
    public MarshallerController marshaller;

    [Header("Gates")]
    public Transform[] gates;
    public GameObject targetIndicator;

    [Header("Header")]
    public TMP_Text phaseText;

    [Header("Instructions")]
    public TMP_Text instructionText;
    public TMP_Text feedbackText;

    [Header("Aircraft Data")]
    public TMP_Text distanceText;
    public TMP_Text offsetText;
    public TMP_Text headingText;

    [Header("Results")]
    public GameObject resultPanel;
    public TMP_Text resultText;

    private Phase currentPhase;
    private Transform currentGate;

    private int assignedGate;
    private int mistakes;

    void Start()
    {
        NewRound();
    }

    void Update()
    {
        UpdateAircraftData();

        // Wait until the aircraft has stopped moving
        // before accepting the cut-engines phase.
        if (currentPhase == Phase.Taxiing &&
            waitingForStop &&
            aircraft.IsStopped())
        {
            waitingForStop = false;
            SetPhase(Phase.Parked);
        }
    }

    private bool waitingForStop;

    public void NewRound()
    {
        aircraft.ResetAircraft();

        assignedGate = Random.Range(0, gates.Length);
        currentGate = gates[assignedGate];

        Vector3 indicatorPosition = targetIndicator.transform.position;

        indicatorPosition.x = currentGate.position.x;
        indicatorPosition.z = currentGate.position.z;

        targetIndicator.transform.position = indicatorPosition;

        mistakes = 0;
        waitingForStop = false;

        targetIndicator.SetActive(false);
        resultPanel.SetActive(false);

        marshaller.ResetSelections();
        marshaller.ShowWaiting();

        feedbackText.text =
            "Select a movement for each arm.";

        SetPhase(Phase.IdentifyGate);
    }

    void SetPhase(Phase phase)
    {
        currentPhase = phase;

        phaseText.text = "PHASE: " + phase;

        switch (phase)
        {
            case Phase.IdentifyGate:
                instructionText.text =
                    "Identify the assigned gate.";
                break;

            case Phase.StartEngine:
                instructionText.text =
                    "Signal the aircraft to start its engine.";
                break;

            case Phase.Taxiing:
                instructionText.text =
                    "Guide the aircraft to the target.";
                break;

            case Phase.Parked:
                instructionText.text =
                    "Signal the aircraft to cut its engines.";
                break;

            case Phase.Completed:
                instructionText.text =
                    "Round complete.";
                break;
        }
    }

    public void SubmitSignal()
    {
        Signal signal = GetSignal(
            marshaller.LeftAction,
            marshaller.RightAction
        );

        if (signal == Signal.Invalid)
        {
            RejectSignal("Unrecognized arm combination.");
            return;
        }

        if (!IsAllowed(signal))
        {
            RejectSignal(
                "That signal is not valid in this phase."
            );

            return;
        }

        ExecuteSignal(signal);

        marshaller.ResetSelections();
    }

    Signal GetSignal(
        MarshallerController.ArmAction left,
        MarshallerController.ArmAction right)
    {

        if (left == A.Raise && right == A.Raise)
            return Signal.IdentifyGate;

        if (left == A.Circle && right == A.Point)
            return Signal.StartEngine;

        if (left == A.Beckon && right == A.Beckon)
            return Signal.Straight;

        if (left == A.Beckon && right == A.Point)
            return Signal.TurnLeft;

        if (left == A.Point && right == A.Beckon)
            return Signal.TurnRight;

        if (left == A.Down && right == A.Down)
            return Signal.SlowDown;

        if (left == A.Cross && right == A.Cross)
            return Signal.NormalStop;

        if (left == A.RapidCross &&
            right == A.RapidCross)
            return Signal.EmergencyStop;

        if (left == A.Down && right == A.Throat)
            return Signal.CutEngines;

        return Signal.Invalid;
    }

    bool IsAllowed(Signal signal)
    {
        switch (currentPhase)
        {
            case Phase.IdentifyGate:
                return signal == Signal.IdentifyGate;

            case Phase.StartEngine:
                return signal == Signal.StartEngine;

            case Phase.Taxiing:

                if (waitingForStop)
                    return signal == Signal.EmergencyStop;

                return signal == Signal.Straight ||
                       signal == Signal.TurnLeft ||
                       signal == Signal.TurnRight ||
                       signal == Signal.SlowDown ||
                       signal == Signal.NormalStop ||
                       signal == Signal.EmergencyStop;

            case Phase.Parked:
                return signal == Signal.CutEngines;

            default:
                return false;
        }
    }

    void ExecuteSignal(Signal signal)
    {
        switch (signal)
        {
            case Signal.IdentifyGate:

                targetIndicator.SetActive(true);

                feedbackText.text =
                    "Gate identified. Target highlighted.";

                marshaller.ShowValid(
                    "✓",
                    "Identify Gate"
                );

                SetPhase(Phase.StartEngine);

                break;

            case Signal.StartEngine:

                feedbackText.text =
                    "Engine started. Ready to taxi.";

                marshaller.ShowValid(
                    "⟳",
                    "Start Engine"
                );

                SetPhase(Phase.Taxiing);

                break;

            case Signal.Straight:

                aircraft.MoveStraight();

                feedbackText.text =
                    "Aircraft moving straight.";

                marshaller.ShowValid("↑", "Move Straight");

                break;

            case Signal.TurnLeft:

                aircraft.TurnLeft();

                feedbackText.text =
                    "Aircraft turning left.";

                marshaller.ShowValid("←", "Turn Left");

                break;

            case Signal.TurnRight:

                aircraft.TurnRight();

                feedbackText.text =
                    "Aircraft turning right.";

                marshaller.ShowValid("→", "Turn Right");

                break;

            case Signal.SlowDown:

                aircraft.SlowDown();

                feedbackText.text =
                    "Aircraft slowing down.";

                marshaller.ShowValid("↓", "Slow Down");

                break;

            case Signal.NormalStop:

                aircraft.NormalStop();

                waitingForStop = true;

                feedbackText.text =
                    "Aircraft coming to a stop.";

                marshaller.ShowValid("■", "Normal Stop");

                break;

            case Signal.EmergencyStop:

                aircraft.EmergencyStop();

                waitingForStop = false;

                feedbackText.text =
                    "Emergency stop activated.";

                marshaller.ShowValid(
                    "!",
                    "Emergency Stop"
                );

                SetPhase(Phase.Parked);

                break;

            case Signal.CutEngines:

                feedbackText.text =
                    "Engines cut. Round complete.";

                marshaller.ShowValid(
                    "✓",
                    "Cut Engines"
                );

                CompleteRound();

                break;
        }
    }

    void RejectSignal(string reason)
    {
        mistakes++;

        feedbackText.text = reason;

        marshaller.ShowInvalid();
    }

    void CompleteRound()
    {
        SetPhase(Phase.Completed);

        resultPanel.SetActive(true);

        resultText.text =
            "ROUND COMPLETE\n\n" +
            "Gate: " + (char)('A' + assignedGate) +
            "\nMistakes: " + mistakes;
    }

    void UpdateAircraftData()
    {
        Vector3 difference =
            aircraft.transform.position -
            currentGate.position;

        float distance =
            Vector3.Distance(
                aircraft.transform.position,
                currentGate.position
            );

        float offset =
            Vector3.Dot(
                difference,
                currentGate.right
            );

        float heading =
            Vector3.Angle(
                aircraft.transform.forward,
                currentGate.forward
            );

        distanceText.text =
            "Distance: " + distance.ToString("F1") + " m";

        offsetText.text =
            "Offset: " + offset.ToString("F1") + " m";

        headingText.text =
            "Heading: " + heading.ToString("F1") + "°";
    }
}