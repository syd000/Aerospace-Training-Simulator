using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InstrumentDisplay : MonoBehaviour
{
    public InstrumentSimulator simulator;

    [Header("Instrument Values")]
    public TMP_Text airspeedText;
    public TMP_Text altitudeText;
    public TMP_Text headingText;
    public TMP_Text attitudeText;
    public TMP_Text turnText;
    public TMP_Text verticalSpeedText;

    [Header("Airspeed")]
    public RectTransform airspeedNeedle;

    [Header("Attitude")]
    public RectTransform horizon;

    [Header("Altimeter")]
    public RectTransform altitudeNeedle;

    [Header("Turn Coordinator")]
    public RectTransform turnAircraft;
    public RectTransform turnBall;

    [Header("Heading")]
    public RectTransform compassCard;

    [Header("Vertical Speed")]
    public RectTransform verticalSpeedNeedle;

    [Header("Information Panel")]
    public GameObject infoPanel;
    public TMP_Text infoTitle;
    public TMP_Text infoDescription;

    [Header("Question UI")]
    public TMP_Text questionText;
    public TMP_Text[] answerTexts;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;
    public GameObject feedbackPanel;

    void Start()
    {
        // Hide the instrument information panel
        HideInfo();

        feedbackPanel.SetActive(false);

        // Initial instrument values
        airspeedText.text = "--";
        altitudeText.text = "--";
        headingText.text = "--";
        attitudeText.text = "PITCH --°  BANK --°";
        turnText.text = "-- °/s";
        verticalSpeedText.text = "--";

        // Initial question and feedback
        questionText.text = "Click Generate to start!";
        feedbackText.text = "";

        // Initial answer buttons
        for (int i = 0; i < answerTexts.Length; i++)
        {
            answerTexts[i].text = "";
        }

        // Initial score
        scoreText.text = "Score: 0";
    }

    public void RefreshDisplay()
    {
        AircraftData data = simulator.data;

        // Digital readings
        airspeedText.text = data.airspeed.ToString("F0");
        altitudeText.text = data.altitude.ToString("F0");
        headingText.text = data.heading.ToString("F0") + "°";

        attitudeText.text =
            "PITCH " + data.pitch.ToString("F0") +
            "°  BANK " + data.bank.ToString("F0") + "°";

        turnText.text = data.turnRate.ToString("F1") + "°/s";

        verticalSpeedText.text =
            data.verticalSpeed.ToString("F0");

        // Airspeed needle: 0–200 knots
        SetNeedle(airspeedNeedle, data.airspeed, 0, 200);

        // Attitude: move and rotate the horizon
        if (horizon != null)
        {
            horizon.localRotation =
                Quaternion.Euler(0, 0, -data.bank);

            Vector2 position = horizon.anchoredPosition;
            position.y = -data.pitch * 3f;
            horizon.anchoredPosition = position;
        }

        // Simplified altimeter needle: 0–10,000 feet
        SetNeedle(altitudeNeedle, data.altitude, 0, 10000);

        // Turn coordinator: aircraft tilts with turn rate
        if (turnAircraft != null)
        {
            turnAircraft.localRotation =
                Quaternion.Euler(0, 0, -data.turnRate * 15f);
        }

        // Inclinometer ball moves with slip
        if (turnBall != null)
        {
            Vector2 position = turnBall.anchoredPosition;
            position.x = data.slip * 35f;
            turnBall.anchoredPosition = position;
        }

        // Heading card rotates opposite aircraft heading
        if (compassCard != null)
        {
            compassCard.localRotation =
                Quaternion.Euler(0, 0, -data.heading);
        }

        // Vertical speed: -2000 to +2000 ft/min
        SetNeedle(verticalSpeedNeedle,
            data.verticalSpeed, -2000, 2000);
    }

    void SetNeedle(
        RectTransform needle,
        float value,
        float minValue,
        float maxValue)
    {
        if (needle == null)
            return;

        float t = Mathf.InverseLerp(minValue, maxValue, value);

        float angle = Mathf.Lerp(135f, -135f, t);

        needle.localRotation =
            Quaternion.Euler(0, 0, angle);
    }

    public void RefreshQuestion(InstrumentQuestion question)
    {
        feedbackPanel.SetActive(false);

        questionText.text = question.question;

        for (int i = 0; i < answerTexts.Length; i++)
        {
            if (i < question.answers.Length)
                answerTexts[i].text = question.answers[i];
            else
                answerTexts[i].text = "";
        }
    }

    public void ShowFeedback(
        string message,
        string explanation,
        bool correct)
    {
        feedbackPanel.SetActive(true);

        feedbackText.text = message + "\n" + explanation;

        feedbackText.color = correct
            ? new Color(0.3f, 0.8f, 0.4f)
            : new Color(0.9f, 0.35f, 0.3f);
    }

    public void RefreshScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void ShowInfo(
        string title,
        string description)
    {
        infoPanel.SetActive(true);

        infoTitle.text = title;
        infoDescription.text = description;
    }

    public void HideInfo()
    {
        infoPanel.SetActive(false);
    }

    public void ShowInstrumentInfo(int id)
    {
        infoPanel.SetActive(true);

        switch (id)
        {
            case 0:
                ShowInfo(
                    "AIRSPEED INDICATOR",
                    "Displays indicated airspeed. Read the speed in knots (KTS). Shows how fast the aircraft is moving through the air."
                );
                break;

            case 1:
                ShowInfo(
                    "ATTITUDE INDICATOR",
                    "Displays the aircraft's pitch and bank. Look at the aircraft symbol relative to the horizon. Shows the aircraft's orientation relative to the horizon."
                );
                break;

            case 2:
                ShowInfo(
                    "ALTIMETER",
                    "Displays indicated altitude. Read the altitude in feet. Increasing readings indicate a gain in altitude."
                );
                break;

            case 3:
                ShowInfo(
                    "TURN COORDINATOR",
                    "Indicates turn behavior and coordination. Observe the miniature airplane and inclinometer ball. Helps interpret the aircraft's turning behavior and coordination."
                );
                break;

            case 4:
                ShowInfo(
                    "HEADING INDICATOR",
                    "Displays the aircraft's heading. Read the direction in degrees. Indicates the direction the aircraft is pointing."
                );
                break;

            case 5:
                ShowInfo(
                    "VERTICAL SPEED INDICATOR",
                    "Displays the rate of climb or descent. Read the rate in feet per minute (FT/MIN). Positive values indicate climbing; negative values indicate descending."
                );
                break;
        }
    }
}