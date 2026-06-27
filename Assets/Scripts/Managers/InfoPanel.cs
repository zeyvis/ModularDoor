using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private GameObject _infoPanel;
    [SerializeField] private TextMeshProUGUI _infoPanelText;

    /// <summary>
    /// opens the panel and writes the information message
    /// </summary>
    /// <param name="infoText"> It is the content of the message on the panel</param>
    public void OpenInfoPanel(string infoText)
    {
        _infoPanel.SetActive(true);
        _infoPanelText.text = infoText;
    }
    public void CloseInfoPanel()
    {
        _infoPanel.SetActive(false);
    }


    public void OnEnable()
    {
        InteractionEvents.OnInteractionStarted += OpenInfoPanel;
        InteractionEvents.OnInteractionEnded += CloseInfoPanel;
    }
    public void OnDisable()
    {
        InteractionEvents.OnInteractionStarted -= OpenInfoPanel;
        InteractionEvents.OnInteractionEnded -= CloseInfoPanel;
    }
}
