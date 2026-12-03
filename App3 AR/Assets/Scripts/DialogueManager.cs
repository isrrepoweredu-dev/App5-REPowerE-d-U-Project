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
    public TextMeshProUGUI housemanipulation;
    public TextMeshProUGUI backmenu;
    public TextMeshProUGUI coldWeather;
    public TextMeshProUGUI hotWeather;
    public TextMeshProUGUI representative;
    public TextMeshProUGUI thermostatInfo;

    [Header("Materials")]
    public Material heatPumpDefaultMat;
    public Material acIndoorDefaultMat;
    public Material shaderHologram;


    // Reference to winter/summer toggle objects
    public GameObject winterToggle;
    public GameObject summerToggle;
    public GameObject thermostatToggle;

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
    private GameObject acIndoor;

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
            case "PT": coldWeather.text = "Tempo Frio"; break;
            case "ES": coldWeather.text = "Clima frío"; break;
            case "DE": coldWeather.text = "Kaltes Wetter"; break;
            case "SK": coldWeather.text = "Chladné počasie"; break;
            default: coldWeather.text = "Cold Weather"; break;
        }

        switch (Language.Current)
        {
            case "PT": hotWeather.text = "Tempo Quente"; break;
            case "ES": hotWeather.text = "Clima cálido"; break;
            case "DE": hotWeather.text = "Warmes Wetter"; break;
            case "SK": hotWeather.text = "Horúce počasie"; break;
            default: hotWeather.text = "Hot Weather"; break;
        }

        switch (Language.Current)
        {
            case "PT": thermostatInfo.text = "Informações do Termóstato"; break;
            case "ES": thermostatInfo.text = "Información sobre el termostato"; break;
            case "DE": thermostatInfo.text = "Thermostat-Informationen"; break;
            case "SK": thermostatInfo.text = "Informácie o termostate"; break;
            default: thermostatInfo.text = "Thermostat Info"; break;
        }

        switch (Language.Current)
        {
            case "PT": representative.text = "Esta é uma tabela representativa de uma poupança real de energia num escritório de equipa, que demonstra o valor positivo da instalação de um termóstato inteligente."; break;
            case "ES": representative.text = "Esta es una tabla representativa del ahorro energético real en una oficina colectiva, que muestra el valor positivo de instalar un termostato inteligente."; break;
            case "DE": representative.text = "Dies ist eine beispielhafte Tabelle zu den tatsächlichen Energieeinsparungen in einem Team-Büro, die den Nutzen der Installation eines smarten Thermostats verdeutlicht."; break;
            case "SK": representative.text = "Toto je reprezentatívna tabuľka skutočnej úspory energie v kancelárii, ktorá ukazuje pozitívny prínos inštalácie inteligentného termostatu."; break;
            default: representative.text = "This is a representative table of a real energy saving in a team office, that shows the positive value of installing a smart thermostat."; break;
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
            //nextButton.interactable = false;
        }

        if (index == 2)
        {
            heatPump = FindObjectByTagWithRetry("heatpump");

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
            
        }

        if(index == 3)
        {
            // Add functionality for dialogue 3 here
            Debug.Log("Dialogue 3 displayed");

            

            winterToggle.SetActive(true);
            summerToggle.SetActive(true);
        }

        if(index == 4)
        {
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
        }

        if (index == 5)
        {
            // This will be called when moving to the next dialogue after case 3
            // Turn air conditioner material back to default
            thermostatToggle.SetActive(true);

        }

        if(index == 6)
        {
            if (acIndoor != null && acIndoorDefaultMat != null)
            {
                Renderer acRenderer = acIndoor.GetComponent<Renderer>();
                if (acRenderer != null)
                {
                    acRenderer.material = acIndoorDefaultMat;
                    Debug.Log("AC unit material restored to default");
                }
            }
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
                    

                break;

            case 1:
                // Add functionality for dialogue 2 here
                break;


            case 2:
                
                break;

            case 3:
                // Add functionality for dialogue 4 here
                Debug.Log("Dialogue 4 displayed");

                
                break;

            case 4:
                // This will be called when moving to the next dialogue after case 3
                // Turn air conditioner material back to default
               
                break;

            case 5:
                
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