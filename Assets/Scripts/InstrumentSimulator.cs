
using UnityEngine;

public class InstrumentSimulator : MonoBehaviour
{
    public AircraftData data = new AircraftData();
    public InstrumentDisplay display;

    public int score;

    InstrumentQuestion currentQuestion;
    bool answered;

    public void Generate()
    {
        GenerateReadings();
        display.RefreshDisplay();

        GenerateQuestion();
        display.RefreshQuestion(currentQuestion);
    }

    public void NextQuestion()
    {
        if (!answered)
            return;

        Generate();
    }

    void GenerateReadings()
    {
        data.airspeed = Random.Range(80f, 160f);
        data.altitude = Random.Range(1000f, 8000f);
        data.heading = Random.Range(0f, 360f);

        data.pitch = Random.Range(-10f, 10f);
        data.bank = Random.Range(-30f, 30f);

        data.turnRate = Random.Range(-3f, 3f);
        data.slip = Random.Range(-1f, 1f);

        data.verticalSpeed = Random.Range(-1500f, 1500f);
    }

    void GenerateQuestion()
    {
        answered = false;

        switch (Random.Range(0, 6))
        {
            case 0:
                AskAirspeed();
                break;

            case 1:
                AskAttitude();
                break;

            case 2:
                AskAltitude();
                break;

            case 3:
                AskTurnCoordinator();
                break;

            case 4:
                AskHeading();
                break;

            case 5:
                AskVerticalSpeed();
                break;
        }
    }

    void AskAirspeed()
    {
        int value = Mathf.RoundToInt(data.airspeed);

        currentQuestion = new InstrumentQuestion
        {
            question = "What indicated airspeed is shown?",
            answers = new string[]
            {
                value + " knots",
                (value + 20) + " knots",
                Mathf.Max(0, value - 20) + " knots"
            },
            correctIndex = 0,
            explanation = "The airspeed indicator reads " + value +
                " knots. This is the aircraft's indicated airspeed."
        };
    }

    void AskAttitude()
    {
        string pitch = data.pitch >= 0 ? "nose-up" : "nose-down";
        string bank = data.bank >= 0 ? "right bank" : "left bank";

        string correct = pitch + ", " + bank;

        string wrongPitch = data.pitch >= 0 ? "nose-down" : "nose-up";
        string wrongBank = data.bank >= 0 ? "left bank" : "right bank";

        currentQuestion = new InstrumentQuestion
        {
            question = "Look at the attitude indicator. Which description matches the aircraft?",
            answers = new string[]
            {
                correct,
                wrongPitch + ", " + bank,
                pitch + ", " + wrongBank
            },
            correctIndex = 0,
            explanation = "The attitude indicator shows " + correct +
                ". Pitch describes the nose's position relative to the horizon; bank describes the aircraft's sideways tilt."
        };
    }

    void AskAltitude()
    {
        int value = Mathf.RoundToInt(data.altitude);

        currentQuestion = new InstrumentQuestion
        {
            question = "What indicated altitude is shown on the altimeter?",
            answers = new string[]
            {
                value.ToString("N0") + " ft",
                (value + 500).ToString("N0") + " ft",
                Mathf.Max(0, value - 500).ToString("N0") + " ft"
            },
            correctIndex = 0,
            explanation = "The altimeter shows approximately " +
                value.ToString("N0") +
                " feet of indicated altitude. It tells you your altitude, not your rate of climb."
        };
    }

    void AskTurnCoordinator()
    {
        string turn = GetTurnDirection(data.turnRate);
        string ball = GetBallPosition(data.slip);

        string correct = turn + "; ball " + ball;

        string oppositeTurn =
            turn == "right turn" ? "left turn" : "right turn";

        string oppositeBall =
            ball == "right" ? "left" :
            ball == "left" ? "right" : "right";

        string wrong1 = oppositeTurn + "; ball " + ball;
        string wrong2 = turn + "; ball " + oppositeBall;

        currentQuestion = new InstrumentQuestion
        {
            question = "Interpret the turn coordinator. Which description matches the airplane and inclinometer ball?",
            answers = new string[]
            {
                correct,
                wrong1,
                wrong2
            },
            correctIndex = 0,
            explanation = "The turn rate indicates a " + turn +
                ". The inclinometer ball is " + ball +
                ". The ball helps show whether the turn is coordinated."
        };
    }

    void AskHeading()
    {
        string[] directions = { "North", "East", "South", "West" };

        int directionIndex =
            Mathf.RoundToInt(data.heading / 90f) % 4;

        string correct = directions[directionIndex];

        currentQuestion = new InstrumentQuestion
        {
            question = "The heading indicator shows " +
                Mathf.RoundToInt(data.heading) +
                "°. Which cardinal direction is the aircraft heading closest to?",
            answers = new string[]
            {
                correct,
                directions[(directionIndex + 1) % 4],
                directions[(directionIndex + 2) % 4]
            },
            correctIndex = 0,
            explanation = "A heading near " +
                Mathf.RoundToInt(data.heading) +
                "° is closest to " + correct +
                ". North is 360°/0°, East is 90°, South is 180°, and West is 270°."
        };
    }

    void AskVerticalSpeed()
    {
        int value = Mathf.RoundToInt(data.verticalSpeed);

        string movement =
            value > 0 ? "climbing" :
            value < 0 ? "descending" : "maintaining level vertical motion";

        string correct = movement + " at " +
            Mathf.Abs(value).ToString("N0") + " ft/min";

        string wrongMovement =
            value > 0 ? "descending" : "climbing";

        string wrong = wrongMovement + " at " +
            Mathf.Abs(value).ToString("N0") + " ft/min";

        currentQuestion = new InstrumentQuestion
        {
            question = "What vertical motion does the VSI indicate?",
            answers = new string[]
            {
                correct,
                wrong,
                "No vertical movement (0 ft/min)"
            },
            correctIndex = 0,
            explanation = "The VSI reads " +
                value.ToString("N0") +
                " feet per minute. Positive values indicate a climb; negative values indicate a descent."
        };
    }

    string GetTurnDirection(float rate)
    {
        if (Mathf.Abs(rate) < 0.4f)
            return "approximately straight flight";

        return rate > 0 ? "right turn" : "left turn";
    }

    string GetBallPosition(float slip)
    {
        if (Mathf.Abs(slip) < 0.2f)
            return "centered";

        return slip > 0 ? "right" : "left";
    }

    public void Answer(int selectedIndex)
    {
        if (answered || currentQuestion == null)
            return;

        answered = true;

        if (selectedIndex == currentQuestion.correctIndex)
        {
            score++;
            display.ShowFeedback(
                "Correct!",
                currentQuestion.explanation,
                true
            );
        }
        else
        {
            display.ShowFeedback(
                "Incorrect.",
                currentQuestion.explanation,
                false
            );
        }

        display.RefreshScore(score);
    }
}
