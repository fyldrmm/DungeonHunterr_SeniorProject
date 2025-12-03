using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public string[] dialogueLines; // List of lines
    public GameObject dialogueCanvas; // The canvas above head
    public Text dialogueText; // The text component

    private int currentLineIndex = 0;
    private bool playerInRange = false;

    void Start()
    {
        if (dialogueCanvas != null) dialogueCanvas.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            AdvanceDialogue();
        }
    }

    void AdvanceDialogue()
    {
        // Show the box if hidden
        if (dialogueCanvas != null) dialogueCanvas.SetActive(true);

        // Set text
        if (dialogueText != null && dialogueLines.Length > 0)
        {
            dialogueText.text = dialogueLines[currentLineIndex];
            
            // Move to next line
            currentLineIndex++;
            
            // Loop back to start
            if (currentLineIndex >= dialogueLines.Length)
            {
                currentLineIndex = 0;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            // Hide box when player leaves
            if (dialogueCanvas != null) dialogueCanvas.SetActive(false);
        }
    }
}