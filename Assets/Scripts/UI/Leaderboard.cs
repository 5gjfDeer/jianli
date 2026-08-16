using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leaderboard : MonoBehaviour
{
    public List<ScoreRecord> scoreRecords;
    private List<int> scoreList;
    private List<string> nameList;
    private void OnEnable()
    {
        PlayFabManager.instance.GetLeaderboardData(()=> {
            SetLeaderboardData();
        });
        scoreList = GameManager.instance.GetScoreListData();
    }

    public void SetLeaderboardData()
    {
        int lenth = scoreRecords.Count;
        nameList = PlayFabManager.instance.nameList;
        for (int i = 0; i < lenth; i++)
        {
            if (i < scoreList.Count)
            {
                scoreRecords[i].SetScoreText(scoreList[i]);
                scoreRecords[i].SetName(nameList[i]);
                scoreRecords[i].gameObject.SetActive(true);
            }
            else
            {
                scoreRecords[i].gameObject.SetActive(false);
            }
        }
    }

    public void BackDead()
    {
        gameObject.SetActive(false);
    }
}
