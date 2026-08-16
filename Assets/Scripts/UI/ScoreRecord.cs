using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreRecord : MonoBehaviour
{
    public Text ScoreText;
    public Text playerName;
    public void SetScoreText(int point)
    {
        ScoreText.text = point.ToString();
    }

    public void SetName(string name)
    {
        if (name == PlayFabManager.instance.playerName)
            playerName.color = Color.blue;
        else
            playerName.color = Color.black;
        playerName.text = name;
    }
}
