using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MarshallerController : MonoBehaviour
{
    public enum ArmAction
    {
        None, Raise, Beckon, Point, Down, Cross, Circle, Throat
    }

    [Header("Arm Selections")]
    public TMP_Text leftSelectionText;
    public TMP_Text rightSelectionText;

    [Header("Arm Buttons")]
    [SerializeField] private Transform leftButtonFolder;
    [SerializeField] private Transform rightButtonFolder;

    private Button[] leftButtons;
    private Button[] rightButtons;

    [SerializeField] private Color normalColor =
        new Color32(41, 62, 85, 255);

    [SerializeField] private Color selectedColor =
        new Color32(56, 189, 248, 255);

    [Header("Marshaller Placeholder")]
    public TMP_Text signalEmoji;
    public TMP_Text signalText;

    [Header("Character Visuals")]
    public MarshallerVisuals visuals;

    [Header("Clipboard")]
    public RectTransform clipboardPanel;
    public float slideSpeed = 10f;

    private Vector2 openPosition = new Vector2(335, -35);
    private Vector2 closedPosition = new Vector2(-290, -35);
    private Vector2 targetPosition;
    private bool clipboardOpen;

    private ArmAction leftAction = ArmAction.None;
    private ArmAction rightAction = ArmAction.None;

    public ArmAction LeftAction => leftAction;
    public ArmAction RightAction => rightAction;

    // Collect all arm buttons before any Start method runs.
    void Awake()
    {
        leftButtons = leftButtonFolder.GetComponentsInChildren<Button>(true);
        rightButtons = rightButtonFolder.GetComponentsInChildren<Button>(true);
    }

    // Initialize the clipboard and marshaller display.
    void Start()
    {
        ShowWaiting();

        clipboardPanel.anchoredPosition = closedPosition;
        targetPosition = closedPosition;
        clipboardOpen = false;
    }

    // Smoothly slide the clipboard toward its target position.
    void Update()
    {
        clipboardPanel.anchoredPosition = Vector2.Lerp(
            clipboardPanel.anchoredPosition,
            targetPosition,
            slideSpeed * Time.unscaledDeltaTime
        );
    }

    // Assign the selected left arm action.
    public void SetLeft(string action)
    {
        if (System.Enum.TryParse(action, out ArmAction result))
        {
            leftAction = result;
            visuals.SetNeutral();
            UpdateSelections();
        }
    }

    // Assign the selected right arm action.
    public void SetRight(string action)
    {
        if (System.Enum.TryParse(action, out ArmAction result))
        {
            rightAction = result;
            visuals.SetNeutral();
            UpdateSelections();
        }
    }

    // Update selection labels and button highlights.
    void UpdateSelections()
    {
        leftSelectionText.text = "Selected: " + leftAction;
        rightSelectionText.text = "Selected: " + rightAction;

        HighlightButtons(leftButtons, leftAction);
        HighlightButtons(rightButtons, rightAction);
    }

    // Highlight the button matching the selected arm action.
    void HighlightButtons(Button[] buttons, ArmAction selected)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            ColorBlock colors = buttons[i].colors;

            colors.normalColor = i + 1 == (int)selected
                ? selectedColor : normalColor;

            colors.selectedColor = colors.normalColor;

            buttons[i].colors = colors;
        }
    }

    // Clear both arm selections.
    public void ResetSelections()
    {
        leftAction = ArmAction.None;
        rightAction = ArmAction.None;

        UpdateSelections();
    }

    // Display the default waiting message.
    public void ShowWaiting()
    {
        signalEmoji.text = "-";
        signalText.text = "Awaiting signal";
        signalText.color = Color.white;
        visuals.SetNeutral();
    }

    // Display a recognized signal.
    public void ShowValid(string symbol, string signalName)
    {
        signalEmoji.text = symbol;
        signalText.text = signalName;
        signalText.color = new Color(0.20f, 0.83f, 0.60f);
        visuals.SetHappy();
    }

    // Display an unrecognized or invalid signal.
    public void ShowInvalid()
    {
        signalEmoji.text = "?";
        signalText.text = "Invalid signal";
        signalText.color = new Color(0.97f, 0.44f, 0.44f);
        visuals.SetConfused();
    }

    // Toggle the clipboard between open and closed positions.
    public void ToggleClipboard()
    {
        clipboardOpen = !clipboardOpen;
        targetPosition = clipboardOpen ? openPosition : closedPosition;
    }

    // Slide the clipboard closed.
    public void CloseClipboard()
    {
        clipboardOpen = false;
        targetPosition = closedPosition;
    }
}