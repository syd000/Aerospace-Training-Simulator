using UnityEngine;
using TMPro;

public class MarshallerController : MonoBehaviour
{
    public enum ArmAction
    {
        None,
        Neutral,
        Raise,
        Extend,
        Beckon,
        Down,
        Point,
        Circle,
        Cross,
        RapidCross,
        Throat
    }

    [Header("Arm Selections")]
    public TMP_Text leftSelectionText;
    public TMP_Text rightSelectionText;

    [Header("Marshaller Placeholder")]
    public TMP_Text signalEmoji;
    public TMP_Text signalText;

    [Header("Clipboard")]
    public GameObject clipboardPanel;

    private ArmAction leftAction = ArmAction.None;
    private ArmAction rightAction = ArmAction.None;

    public ArmAction LeftAction => leftAction;
    public ArmAction RightAction => rightAction;

    void Start()
    {
        ResetSelections();

        clipboardPanel.SetActive(false);

        ShowWaiting();
    }

    public void SetLeft(string action)
    {
        if (System.Enum.TryParse(action, out ArmAction result))
        {
            leftAction = result;
            UpdateSelections();
        }
    }

    public void SetRight(string action)
    {
        if (System.Enum.TryParse(action, out ArmAction result))
        {
            rightAction = result;
            UpdateSelections();
        }
    }

    void UpdateSelections()
    {
        leftSelectionText.text = "Selected: " + leftAction;
        rightSelectionText.text = "Selected: " + rightAction;
    }

    public void ResetSelections()
    {
        leftAction = ArmAction.None;
        rightAction = ArmAction.None;

        UpdateSelections();
    }

    public void ShowWaiting()
    {
        signalEmoji.text = "-";
        signalText.text = "Awaiting signal";
        signalText.color = Color.white;
    }

    public void ShowValid(string symbol, string signalName)
    {
        signalEmoji.text = symbol;
        signalText.text = signalName;
        signalText.color = new Color(0.20f, 0.83f, 0.60f);
    }

    public void ShowInvalid()
    {
        signalEmoji.text = "?";
        signalText.text = "Invalid signal";
        signalText.color = new Color(0.97f, 0.44f, 0.44f);
    }

    public void ToggleClipboard()
    {
        clipboardPanel.SetActive(
            !clipboardPanel.activeSelf
        );
    }

    public void CloseClipboard()
    {
        clipboardPanel.SetActive(false);
    }
}