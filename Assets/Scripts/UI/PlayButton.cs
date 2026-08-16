using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    private Button button;

    public GameObject nameInputPanel;
    public Button confirmButton;
    public InputField inputField;
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(StartGame);
        confirmButton.onClick.AddListener(ConfirmName);
    }

    private void StartGame()
    {
        if (PlayFabManager.instance.playerName == null)
        {
            nameInputPanel.SetActive(true);
        }
        else
        {
            nameInputPanel.SetActive(false);

            TransitionManager.instance.Transition("GamePlay");
        }
    }

    private void ConfirmName()
    {
        PlayFabManager.instance.SubmitName(inputField.text);
        nameInputPanel.SetActive(false);
    }
}
