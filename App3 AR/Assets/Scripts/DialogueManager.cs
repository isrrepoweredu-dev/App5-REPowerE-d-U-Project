using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText; // Changed to TMP
    public Button nextButton;
    public TextMeshProUGUI nextButtonText; // Changed to TMP

    [Header("Materials")]
    public Material heatPumpDefaultMat;
    public Material acIndoorDefaultMat;
    public Material shaderHologram;


    // Reference to winter/summer toggle objects
    public GameObject winterToggle;
    public GameObject summerToggle;


    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f; // Time between characters

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues; // Set this in the Inspector

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private GameObject heatPump;
    private GameObject acIndoor;

    void Start()
    {
        // Initialize the dialogue system
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextDialogue);
        }

        // Start with the first dialogue
        StartDialogue();
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }

    private void ShowDialogue(int index)
    {
        if (dialogues == null || index < 0 || index >= dialogues.Length)
        {
            Debug.LogError("Invalid dialogue index");
            return;
        }

        // Disable next button while typing
        if (nextButton != null)
        {
            nextButton.interactable = false;
        }

        // Start the typewriter effect
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(dialogues[index]));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        // Parse rich text tags properly
        string visibleText = "";
        string richTextTag = "";
        bool insideTag = false;

        foreach (char letter in text.ToCharArray())
        {
            if (letter == '<')
            {
                insideTag = true;
                richTextTag += letter;
                continue;
            }
            else if (letter == '>')
            {
                insideTag = false;
                richTextTag += letter;
                visibleText += richTextTag;
                richTextTag = "";
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
                continue;
            }

            if (insideTag)
            {
                richTextTag += letter;
            }
            else
            {
                visibleText += letter;
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        isTyping = false;

        // Enable next button after typing is complete
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    public void NextDialogue()
    {
        // If still typing, complete the text immediately
        if (isTyping)
        {
            CompleteText();
            return;
        }

        currentDialogueIndex++;

        // Check if we've reached the end of dialogues
        if (currentDialogueIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        // Show the next dialogue
        ShowDialogue(currentDialogueIndex);
    }

    private void CompleteText()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        dialogueText.text = dialogues[currentDialogueIndex];
        isTyping = false;

        // Enable next button
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd();
    }

    // Method to find objects by tag with error handling
    private GameObject FindObjectByTagWithRetry(string tag, int maxRetries = 10, float retryDelay = 0.5f)
    {
        GameObject obj = GameObject.FindGameObjectWithTag(tag);

        if (obj == null)
        {
            Debug.LogWarning($"Object with tag '{tag}' not found. Will retry {maxRetries} times...");
            StartCoroutine(RetryFindObject(tag, maxRetries, retryDelay));
        }

        return obj;
    }

    private IEnumerator RetryFindObject(string tag, int maxRetries, float retryDelay)
    {
        int retryCount = 0;
        GameObject obj = null;

        while (obj == null && retryCount < maxRetries)
        {
            yield return new WaitForSeconds(retryDelay);
            obj = GameObject.FindGameObjectWithTag(tag);
            retryCount++;

            if (obj != null)
            {
                Debug.Log($"Successfully found object with tag '{tag}' after {retryCount} retries");
            }
        }

        if (obj == null)
        {
            Debug.LogError($"Failed to find object with tag '{tag}' after {maxRetries} retries");
        }
    }

    // Override this method to add functionality when a dialogue is displayed
    protected virtual void OnDialogueDisplayed(int dialogueIndex)
    {
        switch (dialogueIndex)
        {
            case 0:
                // Add functionality for dialogue 1 here
                Debug.Log("Dialogue 1 displayed");

                // Try to find the heat pump object
                if (heatPump == null)
                {
                    heatPump = FindObjectByTagWithRetry("heatpump");
                }
                break;

            case 1:
                // Add functionality for dialogue 2 here
                Debug.Log("Dialogue 2 displayed");

                // Heat pump material should turn into the hologram shader material
                if (heatPump != null && shaderHologram != null)
                {
                    Renderer heatPumpRenderer = heatPump.GetComponent<Renderer>();
                    if (heatPumpRenderer != null)
                    {
                        heatPumpRenderer.material = shaderHologram;
                        Debug.Log("Heat pump material changed to hologram");
                    }
                    else
                    {
                        Debug.LogError("Heat pump object has no Renderer component");
                    }
                }
                else
                {
                    Debug.LogError("Heat pump object or hologram material not found");
                }
                break;

            case 2:
                // Add functionality for dialogue 3 here
                Debug.Log("Dialogue 3 displayed");

                // Turn heat pump material back to its default material
                if (heatPump != null && heatPumpDefaultMat != null)
                {
                    Renderer heatPumpRenderer = heatPump.GetComponent<Renderer>();
                    if (heatPumpRenderer != null)
                    {
                        heatPumpRenderer.material = heatPumpDefaultMat;
                        Debug.Log("Heat pump material restored to default");
                    }
                }

                // Find and activate winter/summer toggle objects
                if (winterToggle == null)
                {
                  
                    if (winterToggle != null)
                    {
                        winterToggle.SetActive(true);
                        Debug.Log("Winter toggle activated");
                    }
                }

                if (summerToggle == null)
                {
                    
                    if (summerToggle != null)
                    {
                        summerToggle.SetActive(true);
                        Debug.Log("Summer toggle activated");
                    }
                }
                break;

            case 3:
                // Add functionality for dialogue 4 here
                Debug.Log("Dialogue 4 displayed");

                // Try to find the AC unit object
                if (acIndoor == null)
                {
                    acIndoor = FindObjectByTagWithRetry("acunit");
                }

                // Turn air conditioner material to the hologram material
                if (acIndoor != null && shaderHologram != null)
                {
                    Renderer acRenderer = acIndoor.GetComponent<Renderer>();
                    if (acRenderer != null)
                    {
                        acRenderer.material = shaderHologram;
                        Debug.Log("AC unit material changed to hologram");
                    }
                    else
                    {
                        Debug.LogError("AC unit object has no Renderer component");
                    }
                }
                else
                {
                    Debug.LogError("AC unit object or hologram material not found");
                }
                break;

            case 4:
                // This will be called when moving to the next dialogue after case 3
                // Turn air conditioner material back to default
                if (acIndoor != null && acIndoorDefaultMat != null)
                {
                    Renderer acRenderer = acIndoor.GetComponent<Renderer>();
                    if (acRenderer != null)
                    {
                        acRenderer.material = acIndoorDefaultMat;
                        Debug.Log("AC unit material restored to default");
                    }
                }
                break;
        }
    }

    // Override this method to add functionality when the dialogue ends
    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended");
        // Add any final functionality here

        // Ensure all materials are set back to default
        if (heatPump != null && heatPumpDefaultMat != null)
        {
            Renderer heatPumpRenderer = heatPump.GetComponent<Renderer>();
            if (heatPumpRenderer != null)
            {
                heatPumpRenderer.material = heatPumpDefaultMat;
            }
        }

        if (acIndoor != null && acIndoorDefaultMat != null)
        {
            Renderer acRenderer = acIndoor.GetComponent<Renderer>();
            if (acRenderer != null)
            {
                acRenderer.material = acIndoorDefaultMat;
            }
        }
    }

    // Optional: Skip dialogue with keyboard
    void Update()
    {
        // Allow skipping with spacebar or enter
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            NextDialogue();
        }
    }
}