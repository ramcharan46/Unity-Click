using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class ProgressBarGame_FullSpicy : MonoBehaviour
{
    [Header("UI Elements")]
    public Image fillImage;
    public Text messageText;

    [Header("Background Sprite Mood Shift")]
    public SpriteRenderer backgroundSprite;
    public float colorChangeSpeed = 2f;

    [Header("Mood Colors")]
    public Color calmColor = new Color(0.95f, 0.95f, 0.95f);
    public Color uneasyColor = new Color(0.65f, 0.75f, 0.75f);
    public Color anxietyColor = new Color(0.85f, 0.82f, 0.55f);
    public Color panicColor = new Color(0.85f, 0.4f, 0.4f);

    [Header("Progress Settings")]
    [Range(0f,1f)]
    public float progress = 0f;
    public float baseClickIncrease = 0.12f;
    public float baseDecayRate = 0.02f;
    public float clickHardCap = 0.97f;

    [Header("True Ending")]
    public float patienceToWin = 60f;

    float idleTime = 0f;
    float decayRate;
    bool hasWon = false;
    Vector3 fillStartPos;
    float messageTimer = 0f;
    int midMessageIndex = 0;
    bool zeroTriggered = false;

    string[] midUrgeMessages =
    {
        "Click.", "Now.", "Fix it.", "You're losing it.",
        "Why stop?", "Almost.", "Do something.", "Act."
    };

    void Start()
    {
        decayRate = baseDecayRate;
        fillStartPos = fillImage.rectTransform.localPosition;
        fillImage.fillAmount = 0f;
        messageText.text = "";
        backgroundSprite.color = calmColor;
    }

    void Update()
    {
        if (hasWon) return;

        idleTime += Time.deltaTime;

        HandleDecay();
        HandleMidGameSpice();
        UpdateMessages();
        UpdateFillVisual();
        UpdateBackgroundMood();
        CheckZero();

        if (idleTime >= patienceToWin)
            Win();
    }

    public void OnClick()
    {
        if (hasWon) return;

        idleTime = 0f;
        messageTimer = 0f;

        float distanceFromEnd = 1f - progress;
        float scaledIncrease = baseClickIncrease * distanceFromEnd;

        progress += scaledIncrease;
        progress = Mathf.Min(progress, clickHardCap);

        baseClickIncrease *= 0.995f;

        JitterFill();
    }

    void HandleDecay()
    {
        if (idleTime > 2f)
        {
            decayRate = baseDecayRate;

            if (idleTime > 30f && idleTime < 50f)
                decayRate *= 2.5f;

            if (idleTime > 52f)
                decayRate *= 0.3f;

            progress -= Time.deltaTime * decayRate;
        }

        progress = Mathf.Clamp(progress, 0f, clickHardCap);
    }

    void HandleMidGameSpice()
    {
        if (idleTime > 30f && idleTime < 32f)
            progress += Time.deltaTime * 0.05f;

        if (idleTime > 25f && idleTime < 50f)
        {
            fillImage.rectTransform.localPosition =
                fillStartPos + new Vector3(0, Mathf.Sin(Time.time * 24f) * 2f, 0);
        }
    }

    void UpdateMessages()
    {
        if (idleTime < 2f) { messageText.text = "Good."; return; }
        if (idleTime < 8f) { messageText.text = "Keep going."; return; }
        if (idleTime < 15f) { messageText.text = "Almost."; return; }

        if (idleTime >= 25f && idleTime < 50f)
        {
            messageTimer += Time.deltaTime;
            if (messageTimer > 2.2f)
            {
                messageTimer = 0f;
                midMessageIndex = (midMessageIndex + 1) % midUrgeMessages.Length;
            }
            messageText.text = midUrgeMessages[midMessageIndex];
            return;
        }

        if (idleTime >= 50f && idleTime < 58f)
        {
            messageText.text = "";
            return;
        }

        messageText.text = "…";
    }

    void UpdateFillVisual()
    {
        fillImage.fillAmount = progress;

        if (idleTime > 50f)
        {
            fillImage.rectTransform.localPosition =
                Vector3.Lerp(fillImage.rectTransform.localPosition, fillStartPos, Time.deltaTime * 3f);
        }
    }

    void JitterFill()
    {
        fillImage.rectTransform.localPosition =
            fillStartPos + new Vector3(0, Random.Range(-2f, 2f), 0);
    }

    void CheckZero()
    {
        if (!zeroTriggered && progress <= 0f)
        {
            zeroTriggered = true;
            StartCoroutine(ZeroPunish());
        }
    }

    IEnumerator ZeroPunish()
    {
        messageText.text = "";
        yield return new WaitForSeconds(1f);
        messageText.text = "You let it fall apart.";
        yield return new WaitForSeconds(2f);
    }

    // 🌈 MULTI-STAGE MOOD SYSTEM
    void UpdateBackgroundMood()
    {
        Color targetColor = calmColor;

        if (idleTime >= 15f && idleTime < 30f)
            targetColor = uneasyColor;

        else if (idleTime >= 30f && idleTime < 45f)
            targetColor = anxietyColor;

        else if (idleTime >= 45f && idleTime < 60f)
        {
            float pulse = 0.9f + Mathf.Sin(Time.time * 4f) * 0.05f;
            targetColor = panicColor * pulse;
            targetColor.a = 1f;
        }

        else if (idleTime >= 60f)
            targetColor = calmColor;

        backgroundSprite.color =
            Color.Lerp(backgroundSprite.color, targetColor, Time.deltaTime * colorChangeSpeed);
    }

    void Win()
    {
        hasWon = true;
        fillImage.fillAmount = 1f;
        StartCoroutine(LoadEndScreen());
    }

    IEnumerator LoadEndScreen()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("EndScreen");
    }
}
