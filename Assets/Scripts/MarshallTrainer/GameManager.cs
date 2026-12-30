
using UnityEngine;
using TMPro;
using A = MarshallerController.ArmAction;

public class GameManager : MonoBehaviour
{
    public enum Phase { IdentifyGate, StartEngine, Taxiing, Parked, Completed }
    public enum Signal { Invalid, IdentifyGate, StartEngine, Straight, TurnLeft, TurnRight, SlowDown, NormalStop, EmergencyStop, CutEngines }
    public enum ParkingQuality { Incorrect, Acceptable, Excellent }

    [Header("References")]
    public AircraftController aircraft;
    public MarshallerController marshaller;

    [Header("Gates")]
    public Transform[] gates;
    public GameObject targetIndicator;

    [Header("Header")]
    public TMP_Text phaseText, gateText, scoreText, mistakesText;

    [Header("Instructions")]
    public TMP_Text instructionText, feedbackText;

    [Header("Aircraft Data")]
    public TMP_Text distanceText, offsetText, headingText;

    [Header("Results")]
    public GameObject resultPanel;
    public TMP_Text titleText, resultText;
    public TMP_Text distanceResultText, offsetResultText, headingResultText;
    public TMP_Text statisticsText;
    public GameObject continueButton;

    [Header("Parking Tolerances")]
    public float perfectDistance = 10f, acceptableDistance = 20f;
    public float perfectOffset = 6f, acceptableOffset = 14f;
    public float perfectHeading = 20f, acceptableHeading = 50f;

    [Header("Scoring")]
    public int startingScore = 70;
    public int correctSignalPoints = 2, invalidSignalPenalty = 3;
    public int emergencyPenalty = 10, incorrectParkingPenalty = 5;
    public int acceptableParkingBonus = 10, excellentParkingBonus = 20;

    [Header("Randomized Spawn")]
    public float minStartDistance = 25f, maxStartDistance = 40f;
    public float maxStartOffset = 5f, maxStartAngle = 15f;

    private Phase currentPhase;
    private Transform currentGate;
    private int assignedGate;
    private int score, mistakes, correctSignals;
    private int parkingAttempts, emergencyStops;
    private float distance, offset, heading;
    private bool waitingForStop, evaluationOpen;
    private bool[] rewardedSignals;
    private ParkingQuality parkingQuality;

    // Initialize signal tracking and start a round.
    void Start()
    {
        rewardedSignals = new bool[System.Enum.GetValues(typeof(Signal)).Length];
        NewRound();
    }

    // Update aircraft data and evaluate parking after stopping.
    void Update()
    {
        UpdateAircraftData();

        if (currentPhase == Phase.Taxiing && waitingForStop && aircraft.IsStopped())
        {
            waitingForStop = false;
            EvaluateParking();
        }
    }

    // Start a fresh round.
    public void NewRound()
    {
        if (gates == null || gates.Length == 0)
        {
            Debug.LogError("GameManager: Assign at least one gate.");
            return;
        }

        assignedGate = Random.Range(0, gates.Length);
        currentGate = gates[assignedGate];

        if (currentGate == null)
        {
            Debug.LogError("GameManager: A gate reference is missing.");
            return;
        }

        RandomizeAircraft();

        Vector3 indicatorPosition = targetIndicator.transform.position;
        indicatorPosition.x = currentGate.position.x;
        indicatorPosition.z = currentGate.position.z;
        targetIndicator.transform.position = indicatorPosition;

        score = startingScore;
        mistakes = correctSignals = parkingAttempts = emergencyStops = 0;
        waitingForStop = evaluationOpen = false;
        parkingQuality = ParkingQuality.Incorrect;

        System.Array.Clear(rewardedSignals, 0, rewardedSignals.Length);

        targetIndicator.SetActive(false);
        resultPanel.SetActive(false);
        continueButton.SetActive(false);

        marshaller.ResetSelections();
        marshaller.ShowWaiting();

        feedbackText.text = "Select a movement for each arm.";

        UpdateHeader();
        UpdateAircraftData();
        SetPhase(Phase.IdentifyGate);
    }

    // Randomize aircraft position and heading relative to the gate.
    void RandomizeAircraft()
    {
        float startDistance = Random.Range(minStartDistance, maxStartDistance);
        float startOffset = Random.Range(-maxStartOffset, maxStartOffset);
        float startAngle = Random.Range(-maxStartAngle, maxStartAngle);

        Vector3 forward = currentGate.forward;
        Vector3 right = currentGate.right;

        forward.y = right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 position = currentGate.position - forward * startDistance + right * startOffset;
        position.y = aircraft.transform.position.y;

        Quaternion rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0f, startAngle, 0f);
        aircraft.SetSpawn(position, rotation);
    }

    // Change phase and display its instruction.
    void SetPhase(Phase phase)
    {
        currentPhase = phase;
        phaseText.text = "PHASE: " + phase;

        switch (phase)
        {
            case Phase.IdentifyGate: instructionText.text = "Identify the assigned gate."; break;
            case Phase.StartEngine: instructionText.text = "Signal the aircraft to start its engine."; break;
            case Phase.Taxiing: instructionText.text = "Guide the aircraft to the target."; break;
            case Phase.Parked: instructionText.text = "Signal the aircraft to cut its engines."; break;
            case Phase.Completed: instructionText.text = "Round complete."; break;
        }
    }

    // Validate and execute the selected arm combination.
    public void SubmitSignal()
    {
        if (evaluationOpen) return;

        Signal signal = GetSignal(marshaller.LeftAction, marshaller.RightAction);

        if (signal == Signal.Invalid)
        {
            RejectSignal("Unrecognized arm combination.");
            return;
        }

        if (!IsAllowed(signal))
        {
            RejectSignal("That signal is not valid in this phase.");
            return;
        }

        correctSignals++;

        // Reward each signal type only once per round.
        if (!rewardedSignals[(int)signal])
        {
            rewardedSignals[(int)signal] = true;
            ChangeScore(correctSignalPoints);
        }

        ExecuteSignal(signal);
        marshaller.ResetSelections();
        UpdateHeader();
    }

    // Convert two arm actions into a signal.
    Signal GetSignal(A left, A right)
    {
        if (left == A.Raise && right == A.Raise) return Signal.IdentifyGate;
        if (left == A.Circle && right == A.Point) return Signal.StartEngine;
        if (left == A.Beckon && right == A.Beckon) return Signal.Straight;
        if (left == A.Beckon && right == A.Point) return Signal.TurnLeft;
        if (left == A.Point && right == A.Beckon) return Signal.TurnRight;
        if (left == A.Down && right == A.Down) return Signal.SlowDown;
        if (left == A.Cross && right == A.Cross) return Signal.NormalStop;

        // Temporary emergency-stop combination.
        if (left == A.Circle && right == A.Circle) return Signal.EmergencyStop;

        if (left == A.Down && right == A.Throat) return Signal.CutEngines;
        return Signal.Invalid;
    }

    // Check whether a signal is allowed during the current phase.
    bool IsAllowed(Signal signal)
    {
        switch (currentPhase)
        {
            case Phase.IdentifyGate: return signal == Signal.IdentifyGate;
            case Phase.StartEngine: return signal == Signal.StartEngine;

            case Phase.Taxiing:
                if (waitingForStop) return signal == Signal.EmergencyStop;

                return signal == Signal.Straight || signal == Signal.TurnLeft ||
                       signal == Signal.TurnRight || signal == Signal.SlowDown ||
                       signal == Signal.NormalStop || signal == Signal.EmergencyStop;

            case Phase.Parked: return signal == Signal.CutEngines;
            default: return false;
        }
    }

    // Perform the recognized signal.
    void ExecuteSignal(Signal signal)
    {
        switch (signal)
        {
            case Signal.IdentifyGate:
                targetIndicator.SetActive(true);
                feedbackText.text = "Gate identified. Target highlighted.";
                marshaller.ShowValid("Good", "Identify Gate");
                SetPhase(Phase.StartEngine);
                break;

            case Signal.StartEngine:
                feedbackText.text = "Engine started. Ready to taxi.";
                marshaller.ShowValid("Start", "Start Engine");
                SetPhase(Phase.Taxiing);
                break;

            case Signal.Straight:
                aircraft.MoveStraight();
                feedbackText.text = "Aircraft moving straight.";
                marshaller.ShowValid("Up", "Move Straight");
                break;

            case Signal.TurnLeft:
                aircraft.TurnLeft();
                feedbackText.text = "Aircraft turning left.";
                marshaller.ShowValid("Left", "Turn Left");
                break;

            case Signal.TurnRight:
                aircraft.TurnRight();
                feedbackText.text = "Aircraft turning right.";
                marshaller.ShowValid("Right", "Turn Right");
                break;

            case Signal.SlowDown:
                aircraft.SlowDown();
                feedbackText.text = "Aircraft slowing down.";
                marshaller.ShowValid("Down", "Slow Down");
                break;

            case Signal.NormalStop:
                aircraft.NormalStop();
                waitingForStop = true;
                feedbackText.text = "Aircraft coming to a stop.";
                marshaller.ShowValid("Square", "Normal Stop");
                break;

            case Signal.EmergencyStop:
                aircraft.EmergencyStop();
                waitingForStop = false;
                emergencyStops++;
                mistakes++;
                ChangeScore(-emergencyPenalty);
                feedbackText.text = "Emergency stop. Awaiting further commands.";
                marshaller.ShowValid("!", "Emergency Stop");
                break;

            case Signal.CutEngines:
                feedbackText.text = "Engines cut. Round complete.";
                marshaller.ShowValid("Good", "Cut Engines");
                CompleteRound();
                break;
        }
    }

    // Evaluate parking after the aircraft stops.
    void EvaluateParking()
    {
        UpdateAircraftData();
        parkingAttempts++;

        bool perfect = distance <= perfectDistance &&
                       Mathf.Abs(offset) <= perfectOffset &&
                       heading <= perfectHeading;

        bool acceptable = distance <= acceptableDistance &&
                          Mathf.Abs(offset) <= acceptableOffset &&
                          heading <= acceptableHeading;

        if (perfect) parkingQuality = ParkingQuality.Excellent;
        else if (acceptable) parkingQuality = ParkingQuality.Acceptable;
        else parkingQuality = ParkingQuality.Incorrect;

        if (parkingQuality == ParkingQuality.Incorrect)
        {
            mistakes++;
            ChangeScore(-incorrectParkingPenalty);
            feedbackText.text = "Incorrect position. Continue guiding.";
            instructionText.text = "Correct the aircraft's position.";
        }
        else
        {
            feedbackText.text = "Parking successful. Cut the engines.";
            SetPhase(Phase.Parked);
        }

        UpdateHeader();
        ShowParkingResult();
    }

    // Display parking measurements and feedback.
    void ShowParkingResult()
    {
        evaluationOpen = true;
        titleText.text = "PARKING CHECK";

        distanceResultText.text = $"Distance: {distance:F1}";
        offsetResultText.text = $"Offset: {offset:F1}";
        headingResultText.text = $"Heading: {heading:F1}°";
        statisticsText.text = $"Score: {score}/100";

        switch (parkingQuality)
        {
            case ParkingQuality.Excellent:
                resultText.text = "EXCELLENT!";
                resultText.color = Color.green;
                break;

            case ParkingQuality.Acceptable:
                resultText.text = "GOOD PARKING";
                resultText.color = Color.yellow;
                break;

            case ParkingQuality.Incorrect:
                resultText.text = "TRY AGAIN\n" + GetParkingFeedback();
                resultText.color = Color.red;
                break;
        }

        continueButton.SetActive(true);
        resultPanel.SetActive(true);
    }

    // Explain which measurements need correction.
    string GetParkingFeedback()
    {
        string message = "";

        if (distance > acceptableDistance) message += "Too far\n";
        if (Mathf.Abs(offset) > acceptableOffset) message += "Off center\n";
        if (heading > acceptableHeading) message += "Wrong angle\n";

        return message.TrimEnd();
    }

    // Close the parking evaluation.
    public void CloseResult()
    {
        evaluationOpen = false;
        resultPanel.SetActive(false);
    }

    // Record an invalid signal.
    void RejectSignal(string reason)
    {
        mistakes++;
        ChangeScore(-invalidSignalPenalty);
        feedbackText.text = reason;
        marshaller.ShowInvalid();
        UpdateHeader();
    }

    // Keep score between 0 and 100.
    void ChangeScore(int amount)
    {
        score = Mathf.Clamp(score + amount, 0, 100);
    }

    // Display final results after cutting engines.
    void CompleteRound()
    {
        if (parkingQuality == ParkingQuality.Excellent) ChangeScore(excellentParkingBonus);
        else if (parkingQuality == ParkingQuality.Acceptable) ChangeScore(acceptableParkingBonus);

        SetPhase(Phase.Completed);
        UpdateHeader();

        evaluationOpen = true;
        titleText.text = "ROUND COMPLETE";
        resultText.text = GetRating();

        if (score >= 90) resultText.color = Color.green;
        else if (score >= 75) resultText.color = Color.cyan;
        else if (score >= 50) resultText.color = Color.yellow;
        else resultText.color = Color.red;

        distanceResultText.text = $"Distance: {distance:F1}";
        offsetResultText.text = $"Offset: {offset:F1}";
        headingResultText.text = $"Heading: {heading:F1}°";
        statisticsText.text = $"Final score: {score}/100\nCorrect signals: {correctSignals}";

        continueButton.SetActive(false);
        resultPanel.SetActive(true);
    }

    // Convert score into a performance rating.
    string GetRating()
    {
        if (score >= 90) return "EXCELLENT!";
        if (score >= 75) return "GOOD JOB!";
        if (score >= 50) return "KEEP PRACTICING";
        return "TRY AGAIN";
    }

    // Update header information.
    void UpdateHeader()
    {
        gateText.text = "GATE: " + GateName();
        scoreText.text = "SCORE: " + score + "/100";
        mistakesText.text = "MISTAKES: " + mistakes;
    }

    // Convert gate index to A, B, C, etc.
    string GateName()
    {
        return ((char)('A' + assignedGate)).ToString();
    }

    // Calculate horizontal distance, offset and heading.
    void UpdateAircraftData()
    {
        if (aircraft == null || currentGate == null) return;

        Vector3 difference = aircraft.transform.position - currentGate.position;
        difference.y = 0f;

        Vector3 gateForward = currentGate.forward;
        Vector3 gateRight = currentGate.right;
        Vector3 aircraftForward = aircraft.transform.forward;

        gateForward.y = gateRight.y = aircraftForward.y = 0f;

        distance = difference.magnitude;
        offset = Vector3.Dot(difference, gateRight.normalized);
        heading = Vector3.Angle(aircraftForward.normalized, gateForward.normalized);

        distanceText.text = $"Distance: {distance:F1}";
        offsetText.text = $"Offset: {offset:F1}";
        headingText.text = $"Heading: {heading:F1}°";
    }
}
