using System.Collections.Generic;
using UnityEngine;

public class InstrumentSimulator : MonoBehaviour
{
    // Kept public because InstrumentDisplay reads this existing shared data.
    public AircraftData data = new AircraftData();
    [SerializeField] private InstrumentDisplay display;

    private int score, testScenario;
    private bool answered = true, testing = true;
    private InstrumentQuestion currentQuestion;
    private readonly List<InstrumentQuestion> questionPool = new List<InstrumentQuestion>();
    private readonly List<int> questionOrder = new List<int>();
    private int questionCursor;
    private string previousRandomQuestion;

    // Name, speed, altitude, heading, pitch, bank, turn rate, slip, vertical speed.
    private static readonly (string name, float speed, float altitude, float heading, float pitch, float bank, float turn, float slip, float vsi)[] Tests =
    {
        ("Straight and Level", 100,5000,0,0,0,0,0,0),
        ("Climb East", 80,5000,90,8,0,0,0,500),
        ("Descent South", 110,5000,180,-5,0,0,0,-500),
        ("Coordinated Left Turn", 100,6500,270,0,-20,-3,0,0),
        ("Coordinated Right Turn", 100,6500,45,0,20,3,0,0),
        ("Uncoordinated Right Turn", 100,7500,120,0,20,3,.6f,0),
        ("Dial Calibration", 140,5500,240,0,0,0,0,0),
        ("Extreme Calibration", 160,7500,330,15,30,3,-.6f,1500),
        ("Slow North Climb", 40,1200,0,10,0,0,0,1000),
        ("Fast East Descent", 200,9800,90,-10,0,0,0,-1000),
        ("Northwest Left Slip", 120,3250,315,0,-30,-3,-.8f,0),
        ("Southeast Right Slip", 180,8250,135,0,30,3,.8f,0),
        ("Half Turn Rate Left", 60,1500,270,0,-10,-1.5f,0,-250),
        ("Half Turn Rate Right", 160,4500,90,0,10,1.5f,0,250),
        ("Steep Descent West", 100,10500,270,-15,0,0,0,-2000),
        ("Steep Climb South", 140,12500,180,15,0,0,0,2000),
        ("Heading Wrap 359", 80,1990,359,0,0,0,0,0),
        ("Low Heading 001", 90,1010,1,0,0,0,0,0),
        ("Altitude 999", 100,999,60,0,0,0,0,0),
        ("Altitude 9999", 120,9999,300,0,0,0,0,0)
    };

    private void Awake()
    {
        if (display == null) display = FindFirstObjectByType<InstrumentDisplay>();
    }

    private void Start() => TestCurrentScenario();

    // Existing Generate button: still generates random readings and a question.
    public void Generate()
    {
        testing = false;
        GenerateReadings();
        if (display != null) display.RefreshDisplay();
        GenerateQuestion();
        if (display != null)
        {
            display.RefreshQuestion(currentQuestion);
            display.RefreshTestLabel(0, Tests.Length, "", false);
        }
    }

    public void NextQuestion()
    {
        if (!answered) return;
        if (testing) StartTestQuiz();
        else Generate();
    }

    private void GenerateReadings()
    {
        // Round at generation so the gauge, digital value, and answer agree.
        data.airspeed = Random.Range(40, 201);
        data.altitude = Random.Range(1000, 12001);
        data.heading = Random.Range(0, 360);
        data.pitch = Random.Range(-15, 16);
        data.bank = Random.Range(-30, 31);
        data.turnRate = Random.Range(-6, 7) * .5f;
        data.slip = Random.Range(-5, 6) * .2f;
        data.verticalSpeed = Random.Range(-20, 21) * 100;
    }

    // ---------------- TESTING ----------------

    public void TestCurrentScenario() => LoadTestScenario(testScenario);

    public void LoadTestScenario(int id)
    {
        testScenario = ((id % Tests.Length) + Tests.Length) % Tests.Length;
        var t = Tests[testScenario];
        data.airspeed = t.speed; data.altitude = t.altitude; data.heading = t.heading;
        data.pitch = t.pitch; data.bank = t.bank; data.turnRate = t.turn;
        data.slip = t.slip; data.verticalSpeed = t.vsi;
        testing = true;
        answered = true;
        currentQuestion = null;
        questionOrder.Clear();
        if (display != null)
        {
            display.RefreshDisplay();
            display.ClearQuestion("Inspect the instruments, then click Test Quiz to answer questions about these readings.");
            display.RefreshTestLabel(testScenario, Tests.Length, t.name, true);
        }
    }

    public void NextTestScenario() => LoadTestScenario(testScenario + 1);
    public void PreviousTestScenario() => LoadTestScenario(testScenario - 1);

    // Optional separate button: quizzes the exact currently displayed fixed scenario.
    public void StartTestQuiz()
    {
        testing = true;
        if (questionCursor >= questionOrder.Count || questionOrder.Count == 0)
        {
            BuildQuestionPool();
            questionCursor = 0;
        }
        currentQuestion = questionPool[questionOrder[questionCursor++]];
        answered = false;
        if (display != null)
        {
            display.RefreshDisplay();
            display.RefreshQuestion(currentQuestion);
            display.RefreshTestLabel(testScenario, Tests.Length, Tests[testScenario].name, true);
        }
    }

    // ---------------- QUESTIONS ----------------

    private void GenerateQuestion()
    {
        // Rebuild from the NEW readings every time Generate is pressed.
        BuildQuestionPool();
        int index = questionOrder[0];
        if (questionPool.Count > 1 && questionPool[index].question == previousRandomQuestion)
            index = questionOrder[1];
        currentQuestion = questionPool[index];
        previousRandomQuestion = currentQuestion.question;
        answered = false;
    }

    private void BuildQuestionPool()
    {
        questionPool.Clear();
        questionOrder.Clear();
        int speed = Mathf.RoundToInt(data.airspeed), alt = Mathf.RoundToInt(data.altitude);
        int heading = Mathf.RoundToInt(Mathf.Repeat(data.heading, 360f)) % 360;
        int pitch = Mathf.RoundToInt(data.pitch), bank = Mathf.RoundToInt(data.bank);
        int vsi = Mathf.RoundToInt(data.verticalSpeed);
        float rate = data.turnRate;
        string pitchState = pitch > 0 ? "Nose-up" : pitch < 0 ? "Nose-down" : "Level pitch";
        string bankState = bank > 0 ? "Right bank" : bank < 0 ? "Left bank" : "Wings level";
        string turnState = Mathf.Abs(rate) < .4f ? "Approximately straight" : rate > 0 ? "Right turn" : "Left turn";
        string ballState = Mathf.Abs(data.slip) < .2f ? "Centered" : data.slip > 0 ? "Right" : "Left";
        string verticalState = vsi > 0 ? "Climbing" : vsi < 0 ? "Descending" : "Level vertical motion";
        string[] directions = { "North", "East", "South", "West" };
        string direction = directions[Mathf.RoundToInt(heading / 90f) % 4];

        // Instrument identification / function.
        Add("Which instrument shows indicated airspeed?", "Airspeed indicator", "Altimeter", "Vertical speed indicator", "It measures indicated airspeed through the air.");
        Add("Which instrument shows pitch and bank?", "Attitude indicator", "Heading indicator", "Turn coordinator", "Pitch and bank describe orientation relative to the horizon.");
        Add("Which instrument shows indicated altitude?", "Altimeter", "Vertical speed indicator", "Airspeed indicator", "The altimeter reads altitude in feet, not feet per minute.");
        Add("Which instrument shows the aircraft's heading?", "Heading indicator", "Attitude indicator", "Altimeter", "Heading describes the direction the aircraft points.");
        Add("Which instrument shows rate of climb or descent?", "Vertical speed indicator", "Altimeter", "Airspeed indicator", "The VSI measures vertical rate in feet per minute.");
        Add("Which instrument contains the inclinometer ball?", "Turn coordinator", "Heading indicator", "Attitude indicator", "The ball helps indicate coordination of a turn.");
        Add("Which instrument tells you the direction of bank relative to the horizon?", "Attitude indicator", "Airspeed indicator", "Altimeter", "The attitude indicator displays bank and pitch.");
        Add("Which instrument tells you altitude, rather than how quickly altitude is changing?", "Altimeter", "Vertical speed indicator", "Turn coordinator", "Altitude is a position; vertical speed is a rate.");

        // Exact displayed readings.
        Add("Read the indicated airspeed (gauge or digital value).", speed + " knots", (speed + 20) + " knots", Mathf.Max(0,speed - 20) + " knots", $"Indicated airspeed is {speed} knots.");
        Add("Read the indicated altitude (gauge or digital value).", alt.ToString("N0") + " ft", (alt + 500).ToString("N0") + " ft", Mathf.Max(0,alt - 500).ToString("N0") + " ft", $"The altimeter reads {alt:N0} ft.");
        Add("Read the exact heading (gauge or digital value).", heading.ToString("000") + "°", ((heading + 30) % 360).ToString("000") + "°", ((heading + 330) % 360).ToString("000") + "°", $"Heading is {heading:000}°.");
        Add("Read the signed vertical speed (gauge or digital value).", vsi + " ft/min", (vsi + 500) + " ft/min", (vsi - 500) + " ft/min", $"The VSI reads {vsi} ft/min. Positive means climb, negative means descent.");
        Add("Read the exact pitch from the attitude display.", pitch + "°", (pitch + 5) + "°", (pitch - 5) + "°", $"Pitch is {pitch}°.");
        Add("Read the exact bank from the attitude display.", bank + "°", (bank + 10) + "°", (bank - 10) + "°", $"Bank is {bank}°.");
        Add("Read the signed turn rate from the digital display.", rate.ToString("F1") + "°/s", (rate + 1).ToString("F1") + "°/s", (rate - 1).ToString("F1") + "°/s", $"Turn rate is {rate:F1}°/s.");

        // Interpret visual readings.
        Add("Which cardinal direction is closest to the displayed heading?", direction, directions[(Mathf.RoundToInt(heading / 90f) + 1) % 4], directions[(Mathf.RoundToInt(heading / 90f) + 2) % 4], $"{heading:000}° is closest to {direction}. North 000, East 090, South 180, West 270.");
        Add("What does the pitch indicate?", pitchState, pitch > 0 ? "Nose-down" : "Nose-up", pitch == 0 ? "Nose-down" : "Level pitch", $"Pitch {pitch}° means {pitchState.ToLower()}.");
        Add("What does the bank indicate?", bankState, bank > 0 ? "Left bank" : "Right bank", bank == 0 ? "Left bank" : "Wings level", $"Bank {bank}° means {bankState.ToLower()}.");
        Add("What turn direction does the miniature aircraft indicate?", turnState, turnState == "Right turn" ? "Left turn" : "Right turn", turnState == "Approximately straight" ? "Left turn" : "Approximately straight", $"Turn rate {rate:F1}°/s indicates {turnState.ToLower()}.");
        Add("Where is the inclinometer ball?", ballState, ballState == "Right" ? "Left" : "Right", ballState == "Centered" ? "Left" : "Centered", $"The ball is {ballState.ToLower()}.");
        Add("What vertical motion does the VSI indicate?", verticalState, verticalState == "Climbing" ? "Descending" : "Climbing", verticalState == "Level vertical motion" ? "Descending" : "Level vertical motion", $"The VSI reads {vsi} ft/min: {verticalState.ToLower()}.");
        Add("Which description matches pitch and bank?", pitchState + ", " + bankState, (pitch > 0 ? "Nose-down" : "Nose-up") + ", " + bankState, pitchState + ", " + (bank > 0 ? "Left bank" : "Right bank"), $"The aircraft shows {pitchState.ToLower()} and {bankState.ToLower()}.");
        Add("What is the displayed vertical speed magnitude?", Mathf.Abs(vsi) + " ft/min", (Mathf.Abs(vsi) + 500) + " ft/min", (Mathf.Abs(vsi) + 1000) + " ft/min", $"Magnitude is {Mathf.Abs(vsi)} ft/min; sign gives direction.");
        Add("Which unit belongs to the vertical speed indicator?", "Feet per minute", "Knots", "Degrees", "The VSI measures feet per minute (ft/min).");
        Add("Which unit belongs to the airspeed indicator?", "Knots", "Feet", "Feet per minute", "Indicated airspeed is measured in knots.");
        Add("Which unit belongs to the altimeter?", "Feet", "Knots", "Degrees per second", "The altimeter displays feet.");
        Add("What does a centered ball indicate in this simulator?", "No displayed lateral ball displacement", "A climb", "A higher altitude", "The ball is centered when the simulated slip value is near zero; it does not indicate altitude or climb.");

        for (int i = 0; i < questionPool.Count; i++) questionOrder.Add(i);
        Shuffle(questionOrder);
    }

    private void Add(string question, string correct, string wrong1, string wrong2, string explanation)
    {
        // Prevent duplicate answers at zero / wraparound cases.
        if (correct == wrong1 || correct == wrong2 || wrong1 == wrong2) return;
        string[] answers = { correct, wrong1, wrong2 };
        int correctIndex = 0;
        for (int i = answers.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (answers[i], answers[j]) = (answers[j], answers[i]);
            if (correctIndex == i) correctIndex = j;
            else if (correctIndex == j) correctIndex = i;
        }
        questionPool.Add(new InstrumentQuestion { question = question, answers = answers, correctIndex = correctIndex, explanation = explanation });
    }

    private static void Shuffle(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public void Answer(int selectedIndex)
    {
        if (answered || currentQuestion == null || selectedIndex < 0 || selectedIndex >= currentQuestion.answers.Length) return;
        answered = true;
        bool correct = selectedIndex == currentQuestion.correctIndex;
        if (correct) score++;
        if (display != null)
        {
            display.ShowFeedback(correct ? "Correct!" : "Incorrect.", currentQuestion.explanation, correct);
            display.RefreshScore(score);
        }
    }
}
