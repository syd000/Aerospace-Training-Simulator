using TMPro;
using UnityEngine;

public class InstrumentDisplay : MonoBehaviour
{
    [SerializeField] private InstrumentSimulator simulator;

    [Header("Instrument Values")]
    [SerializeField] private TMP_Text airspeedText, altitudeText, headingText, attitudeText, turnText, verticalSpeedText;

    [Header("Instrument Visuals")]
    [SerializeField] private RectTransform airspeedNeedle, horizon, attitudeBankRing;
    [SerializeField] private RectTransform altitudeNeedle, altitudeThousandsNeedle, altitudeTenThousandsNeedle;
    [SerializeField] private RectTransform turnAircraft, turnBall, compassCard, verticalSpeedNeedle;

    [Header("Information Panel")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TMP_Text infoTitle, infoDescription;

    [Header("Question UI")]
    [SerializeField] private TMP_Text questionText, feedbackText, scoreText;
    [SerializeField] private TMP_Text[] answerTexts;
    [SerializeField] private GameObject feedbackPanel;

    [Header("Testing")]
    [SerializeField] private TMP_Text testScenarioText;

    // Calibrated constants: change here only if your artwork changes.
    private static readonly float[] AirValues = {40,60,80,100,120,140,160,180,200};
    private static readonly float[] AirAngles = {-36,-72,-108,-144,-180,-216,-252,-288,-324};
    private static readonly float[] VsiValues = {-2000,-1500,-1000,-500,0,500,1000,1500,2000};
    private static readonly float[] VsiAngles = {262,220,180,135,90,45,0,-40,-82};
    private const float PitchPixels = 3f, MaxPitch = 20f;
    private const float AltimeterOffset = 0f, HeadingOffset = 120f;
    private const float StandardTurnRate = 3f, StandardTurnAngle = 15f, MaxBallOffset = 35f;

    private void Awake()
    {
        if (simulator == null) simulator = FindFirstObjectByType<InstrumentSimulator>();
    }

    private void Start()
    {
        HideInfo();
        SetActive(feedbackPanel, false);
        SetText(questionText, "Click Generate to start!");
        SetText(feedbackText, "");
        if (answerTexts != null) foreach (TMP_Text answer in answerTexts) SetText(answer, "");
        RefreshScore(0);
    }

    public void RefreshDisplay()
    {
        if (simulator == null) return;
        AircraftData d = simulator.data;
        SetText(airspeedText, d.airspeed.ToString("F0"));
        SetText(altitudeText, d.altitude.ToString("F0"));
        SetText(headingText, (Mathf.RoundToInt(Mathf.Repeat(d.heading,360f)) % 360).ToString("000") + "°");
        SetText(attitudeText, $"PITCH {d.pitch:F0}°  BANK {d.bank:F0}°");
        SetText(turnText, $"{d.turnRate:F1}°/s");
        SetText(verticalSpeedText, d.verticalSpeed.ToString("F0"));

        Rotate(airspeedNeedle, CalibratedAngle(d.airspeed, AirValues, AirAngles));
        UpdateAttitude(d.pitch, d.bank);
        UpdateAltimeter(d.altitude);
        UpdateTurn(d.turnRate, d.slip);
        Rotate(compassCard, HeadingOffset + Mathf.Repeat(d.heading, 360f));
        Rotate(verticalSpeedNeedle, CalibratedAngle(d.verticalSpeed, VsiValues, VsiAngles));
    }

    private void UpdateAttitude(float pitch, float bank)
    {
        if (horizon != null)
        {
            Vector2 p = horizon.anchoredPosition;
            p.y = -Mathf.Clamp(pitch, -MaxPitch, MaxPitch) * PitchPixels;
            horizon.anchoredPosition = p;
            Rotate(horizon, -bank);
        }
        Rotate(attitudeBankRing, -bank);
    }

    private void UpdateAltimeter(float altitude)
    {
        RotateAltitude(altitudeNeedle, altitude, 1000f);
        RotateAltitude(altitudeThousandsNeedle, altitude, 10000f);
        RotateAltitude(altitudeTenThousandsNeedle, altitude, 100000f);
    }

    private void RotateAltitude(RectTransform needle, float altitude, float feetPerRotation)
    {
        Rotate(needle, AltimeterOffset - Mathf.Repeat(altitude / feetPerRotation, 1f) * 360f);
    }

    private void UpdateTurn(float rate, float slip)
    {
        float normalized = Mathf.Clamp(rate / StandardTurnRate, -1.5f, 1.5f);
        Rotate(turnAircraft, -normalized * StandardTurnAngle);
        if (turnBall != null)
        {
            Vector2 p = turnBall.anchoredPosition;
            p.x = Mathf.Clamp(slip, -1f, 1f) * MaxBallOffset;
            turnBall.anchoredPosition = p;
        }
    }

    private static void Rotate(RectTransform target, float angle)
    {
        if (target != null) target.localRotation = Quaternion.Euler(0, 0, angle);
    }

    private static float CalibratedAngle(float value, float[] values, float[] angles)
    {
        if (value <= values[0]) return angles[0];
        for (int i = 1; i < values.Length; i++)
            if (value <= values[i])
                return Mathf.Lerp(angles[i-1], angles[i], Mathf.InverseLerp(values[i-1], values[i], value));
        return angles[angles.Length-1];
    }

    public void RefreshQuestion(InstrumentQuestion q)
    {
        SetActive(feedbackPanel, false);
        if (q == null) return;
        SetText(questionText, q.question);
        if (answerTexts == null) return;
        for (int i = 0; i < answerTexts.Length; i++)
        {
            bool available = i < q.answers.Length;
            SetText(answerTexts[i], available ? q.answers[i] : "");
            if (answerTexts[i] != null && answerTexts[i].transform.parent != null)
            {
                UnityEngine.UI.Button button = answerTexts[i].GetComponentInParent<UnityEngine.UI.Button>();
                if (button != null) button.interactable = available;
            }
        }
    }

    public void ClearQuestion(string message)
    {
        SetActive(feedbackPanel, false);
        SetText(feedbackText, "");
        SetText(questionText, message);
        if (answerTexts != null) foreach (TMP_Text answer in answerTexts) SetText(answer, "");
    }

    public void ShowFeedback(string message, string explanation, bool correct)
    {
        SetActive(feedbackPanel, true);
        SetText(feedbackText, message + "\n" + explanation);
        if (feedbackText != null) feedbackText.color = correct ? new Color(.3f,.8f,.4f) : new Color(.9f,.35f,.3f);
    }

    public void RefreshScore(int score) => SetText(scoreText, "Score: " + score);

    public void RefreshTestLabel(int index, int total, string name, bool testing)
    {
        SetText(testScenarioText, testing ? $"TEST {index + 1}/{total} - {name}" : "PRACTICE MODE");
    }

    public void ShowInfo(string title, string description)
    {
        SetActive(infoPanel, true);
        SetText(infoTitle, title);
        SetText(infoDescription, description);
    }

    public void HideInfo() => SetActive(infoPanel, false);

    public void ShowInstrumentInfo(int id)
    {
        switch (id)
        {
            case 0: ShowInfo("AIRSPEED INDICATOR", "Displays indicated airspeed in knots (KTS). Shows how fast the aircraft moves through the air."); break;
            case 1: ShowInfo("ATTITUDE INDICATOR", "Displays pitch and bank relative to the horizon. Pitch describes nose position; bank describes sideways tilt."); break;
            case 2: ShowInfo("ALTIMETER", "Displays indicated altitude in feet, not vertical speed. The long needle reads hundreds, the medium needle thousands, and the short needle ten-thousands."); break;
            case 3: ShowInfo("TURN COORDINATOR", "The miniature airplane indicates turn behavior. The inclinometer ball helps indicate turn coordination."); break;
            case 4: ShowInfo("HEADING INDICATOR", "Displays the direction the aircraft points, in degrees. North 000/360, East 090, South 180, West 270."); break;
            case 5: ShowInfo("VERTICAL SPEED INDICATOR", "Displays climb or descent rate in feet per minute. Positive is climbing; negative is descending."); break;
        }
    }

    private static void SetText(TMP_Text target, string value) { if (target != null) target.text = value; }
    private static void SetActive(GameObject target, bool value) { if (target != null) target.SetActive(value); }
}
