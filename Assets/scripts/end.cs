using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EndTextController : MonoBehaviour
{
    public Text messageText;        // Assign EndMessageText here
    public string firstText = "You won by not trying";
    public string finalQuote = "Patience is the true path to victory.";
    public float typingSpeed = 0.05f; // seconds per character

    void Start()
    {
        // Start the typing sequence automatically
        StartCoroutine(EndTextSequence());
    }

    IEnumerator EndTextSequence()
    {
        // TYPE FIRST TEXT
        messageText.text = "";
        foreach (char c in firstText)
        {
            messageText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        // SHORT PAUSE
        yield return new WaitForSeconds(1f);

        // BACKSPACE FIRST TEXT
        for (int i = firstText.Length; i >= 0; i--)
        {
            messageText.text = firstText.Substring(0, i);
            yield return new WaitForSeconds(typingSpeed / 2f);
        }

        // SHORT PAUSE
        yield return new WaitForSeconds(0.5f);

        // TYPE FINAL QUOTE
        messageText.text = "";
        foreach (char c in finalQuote)
        {
            messageText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
