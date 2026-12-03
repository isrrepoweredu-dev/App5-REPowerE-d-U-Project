using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class dialoguewater : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText; // Changed to TMP
    public Button nextButton;
    public TextMeshProUGUI nextButtonText; // Changed to TMP
    public GameObject moreinfoToggle;
    public TextMeshProUGUI housemanipulation;
    public TextMeshProUGUI moreinfo;
    public TextMeshProUGUI backmenu;

    [Header("Materials")]
    public Material heatPumpDefaultMat;
    public Material radiatorDefaultMat;
    public Material bathtubDefaultMat;
    public Material watertankDefaultMat;
    public Material shaderHologram;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f; // Time between characters

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues_EN;

    [TextArea(3, 10)]
    public string[] dialogues_PT;

    [TextArea(3, 10)]
    public string[] dialogues_ES;

    [TextArea(3, 10)]
    public string[] dialogues_DE;

    [TextArea(3, 10)]
    public string[] dialogues_SK;

    [TextArea(3, 10)]
    public string[] dialogues; // Set this in the Inspector

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    private GameObject heatPump;
    private GameObject radiator;
    private GameObject bathtub;
    private GameObject watertank;

    void Start()
    {
        // Initialize the dialogue system
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextDialogue);
            switch (Language.Current)
            {
                case "PT": nextButtonText.text = "Seguinte"; break;
                case "ES": nextButtonText.text = "Siguiente"; break;
                case "DE": nextButtonText.text = "Weiter"; break;
                case "SK": nextButtonText.text = "Ďalej"; break;
                default: nextButtonText.text = "Next"; break;
            }
        }

        switch (Language.Current)
        {
            case "PT": housemanipulation.text = "Manipulação da Casa"; break;
            case "ES": housemanipulation.text = "Alternar manipulación del modelo"; break;
            case "DE": housemanipulation.text = "Steuerung umschalten"; break;
            case "SK": housemanipulation.text = "Manipulácia s modelom"; break;
            default: housemanipulation.text = "Model Manipulation Toggle"; break;
        }

        switch (Language.Current)
        {
            case "PT": moreinfo.text = "Mais Informação"; break;
            case "ES": moreinfo.text = "Más información"; break;
            case "DE": moreinfo.text = "Mehr Informationen"; break;
            case "SK": moreinfo.text = "Viac informácií"; break;
            default: moreinfo.text = "More Info"; break;
        }

        switch (Language.Current)
        {
            case "PT": backmenu.text = "Regressar ao Menu Principal"; break;
            case "ES": backmenu.text = "Volver al menú principal"; break;
            case "DE": backmenu.text = "Zurück zum Hauptmenü"; break;
            case "SK": backmenu.text = "Návrat do hlavného menu"; break;
            default: backmenu.text = "Back to Main Menu"; break;
        }

        ApplyLanguage();
        // Start with the first dialogue
        StartDialogue();
    }

    private void ApplyLanguage()
    {
        switch (Language.Current)
        {
            case "PT": dialogues = dialogues_PT; break;
            case "ES": dialogues = dialogues_ES; break;
            case "DE": dialogues = dialogues_DE; break;
            case "SK": dialogues = dialogues_SK; break;
            default: dialogues = dialogues_EN; break;
        }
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
            //ENABLE TO UPDATE
            //nextButton.interactable = false;
        }

        if (index == 2)
        {
            if (heatPump != null && shaderHologram != null)
            {
                Renderer heatPumpRenderer = heatPump.GetComponent<Renderer>();
                heatPumpRenderer.material = shaderHologram;
            }
        }

        if(index == 4)
        {
            if (heatPump != null && shaderHologram != null)
            {
                Renderer heatPumpRenderer = heatPump.GetComponent<Renderer>();
                heatPumpRenderer.material = heatPumpDefaultMat;
            }
            if (watertank != null && shaderHologram != null)
            {
                Renderer watertankRenderer = watertank.GetComponent<Renderer>();
                watertankRenderer.material = shaderHologram;
            }
        }

        if (index == 6)
        {
            if (watertank != null && shaderHologram != null)
            {
                Renderer watertankRenderer = watertank.GetComponent<Renderer>();
                watertankRenderer.material = watertankDefaultMat;
            }
            Renderer radiatorRenderer = radiator.GetComponent<Renderer>();
            radiatorRenderer.material = shaderHologram;
        }

        if(index == 8)
        {
            Renderer bathtubRenderer = bathtub.GetComponent<Renderer>();
            bathtubRenderer.material = shaderHologram;

            Renderer radiatorRenderer = radiator.GetComponent<Renderer>();
            radiatorRenderer.material = radiatorDefaultMat;

        }

        if(index == 10)
        {
            Renderer bathtubRenderer = bathtub.GetComponent<Renderer>();
            bathtubRenderer.material = bathtubDefaultMat;
            moreinfoToggle.SetActive(true);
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
                break;

            case 1:
                // Add functionality for dialogue 2 here
                Debug.Log("Dialogue 2 displayed");

                heatPump = FindObjectByTagWithRetry("heatpump");
                radiator = FindObjectByTagWithRetry("radiator");
                bathtub = FindObjectByTagWithRetry("bathtub");
                watertank = FindObjectByTagWithRetry("watertank");

                break;

            case 2:
                // Add functionality for dialogue 3 here
                Debug.Log("Dialogue 3 displayed");
                
                    break;
        
                
             

        }
    }

    // Override this method to add functionality when the dialogue ends
    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended");
        // Add any final functionality here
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
