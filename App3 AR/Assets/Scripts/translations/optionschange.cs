using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class optionschange : MonoBehaviour
{

    public TextMeshProUGUI airtoair;
    public TextMeshProUGUI water;
    public TextMeshProUGUI batery;
    public TextMeshProUGUI start1;
    public TextMeshProUGUI start2;
    public TextMeshProUGUI start3;

    // Start is called before the first frame update
    void Start()
    {
        switch (Language.Current)
        {
            case "PT": airtoair.text = "Secção da Bomba de Calor Ar-Ar"; break;
            case "ES": airtoair.text = "Air-to-Air Heat Pump Section"; break;
            case "DE": airtoair.text = "Abschnitt: Luft-Luft-Wärmepumpe"; break;
            case "SK": airtoair.text = "Sekcia tepelného čerpadla typu vzduch-vzduch (A/A)"; break;
            default: airtoair.text = "Air-to-Water Heatpump Section"; break;
        }

        switch (Language.Current)
        {
            case "PT": water.text = "Secção da Bomba de Calor Ar-Água"; break;
            case "ES": water.text = "Sección Bomba de calor aire-agua"; break;
            case "DE": water.text = "Abschnitt: Luft-Wasser-Wärmepumpe"; break;
            case "SK": water.text = "Sekcia tepelného čerpadla vzduch-voda (A/W)"; break;
            default: water.text = "Air-to-Water Heatpump Section"; break;
        }

        switch (Language.Current)
        {
            case "PT": batery.text = "Secção de Armazenamento em Bateria"; break;
            case "ES": batery.text = "Sección de almacenamiento de baterías"; break;
            case "DE": batery.text = "Batteriespeichersystem"; break;
            case "SK": batery.text = "Sekcia Batériové úložisko"; break;
            default: batery.text = "Battery Storage Section"; break;
        }

        switch (Language.Current)
        {
            case "PT": start1.text = "Começar"; break;
            case "ES": start1.text = "Empezar"; break;
            case "DE": start1.text = "Start"; break;
            case "SK": start1.text = "Začať"; break;
            default: start1.text = "Start"; break;
        }

        switch (Language.Current)
        {
            case "PT": start2.text = "Começar"; break;
            case "ES": start2.text = "Empezar"; break;
            case "DE": start2.text = "Start"; break;
            case "SK": start2.text = "Začať"; break;
            default: start2.text = "Start"; break;
        }

        switch (Language.Current)
        {
            case "PT": start3.text = "Começar"; break;
            case "ES": start3.text = "Empezar"; break;
            case "DE": start3.text = "Start"; break;
            case "SK": start3.text = "Začať"; break;
            default: start3.text = "Start"; break;
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
