using UnityEngine;
using UnityEngine.UI;
using TMPro;
using A = MarshallerController.ArmAction;

public class MarshallerVisuals : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MarshallerController marshaller;
    [SerializeField] private Image headBody, leftArm, rightArm;
    [SerializeField] private TMP_Text feedbackEmoji;

    [Header("Head and Body")]
    [SerializeField] private Sprite neutralFace, happyFace, confusedFace;

    [Header("Arm Sprites")]
    [SerializeField] private Sprite[] armSprites = new Sprite[8];

    private A lastLeft = (A)(-1);
    private A lastRight = (A)(-1);

    // Initialize the character.
    void Start()
    {
        SetNeutral();
        UpdateCharacter();
    }

    // Refresh only when selections change.
    void Update()
    {
        if (marshaller.LeftAction != lastLeft ||
            marshaller.RightAction != lastRight)
            UpdateCharacter();
    }

    // Update both arms and the signal emoji.
    void UpdateCharacter()
    {
        lastLeft = marshaller.LeftAction;
        lastRight = marshaller.RightAction;

        SetArm(leftArm, lastLeft, false);
        SetArm(rightArm, lastRight, true);

        feedbackEmoji.text = GetEmoji(lastLeft, lastRight);
    }

    // Use original sprites on screen right and flip them on screen left.
    void SetArm(Image arm, A action, bool flip)
    {
        int index = (int)action;

        if (index < 0 || index >= armSprites.Length ||
            armSprites[index] == null) return;

        arm.sprite = armSprites[index];

        Vector3 scale = arm.rectTransform.localScale;
        scale.x = Mathf.Abs(scale.x) * (flip ? -1 : 1);
        arm.rectTransform.localScale = scale;
    }

    // Match selected combinations to their emojis.
    string GetEmoji(A left, A right)
    {
        if (left == A.None && right == A.None) return "-";
        if (left == A.Raise && right == A.Raise) return "⬆️";
        if (left == A.Circle && right == A.Point) return "✅";
        if (left == A.Beckon && right == A.Beckon) return "⬆️";
        if (left == A.Beckon && right == A.Point) return "⬅️";
        if (left == A.Point && right == A.Beckon) return "➡️";
        if (left == A.Down && right == A.Down) return "⬇️";
        if (left == A.Cross && right == A.Cross) return "🛑";
        if (left == A.Circle && right == A.Circle) return "❗";
        if (left == A.Down && right == A.Throat) return "✋";

        return "❓";
    }

    // Display neutral expression.
    public void SetNeutral()
    {
        headBody.sprite = neutralFace;
    }

    // Display correct expression.
    public void SetHappy()
    {
        headBody.sprite = happyFace;
    }

    // Display incorrect expression.
    public void SetConfused()
    {
        headBody.sprite = confusedFace;
    }
}