using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using System;

public class PlayFabManager : MonoBehaviour
{
    public static PlayFabManager instance;
    public List<int> scoreList;
    public List<String> nameList;
    public string playerName;

    private int temp;
    private Action onLeaderboardCompleted;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this.gameObject);
        DontDestroyOnLoad(this);

        Login();
    }
    #region 登录信息
    private void Login()
    {
        //var requst = new LoginWithCustomIDRequest
        //{
        //    CustomId = SystemInfo.deviceUniqueIdentifier,
        //    CreateAccount = true
        //};
        var requst = new LoginWithCustomIDRequest();
        requst.CustomId = SystemInfo.deviceUniqueIdentifier;
        requst.CreateAccount = true;
        requst.InfoRequestParameters = new GetPlayerCombinedInfoRequestParams {
            GetPlayerProfile = true 
        };
        //调用API登录
        PlayFabClientAPI.LoginWithCustomID(requst,OnLoginSuccess, OnError);
    }

    private void OnLoginSuccess(LoginResult requst)
    {
        Debug.Log("Successful login/create account!");
        if (requst.InfoResultPayload.PlayerProfile != null)
        {
            playerName = requst.InfoResultPayload.PlayerProfile.DisplayName;
        }
    }
    #endregion


    #region 排行榜请求
    /// <summary>
    /// 发送数据请求
    /// </summary>
    /// <param name="score">得分</param>
    public void SendLeaderboard(int score)
    {
        temp = score;
        var request = new UpdatePlayerStatisticsRequest();
        request.Statistics = new List<StatisticUpdate>() 
        { 
            new StatisticUpdate{ 
                StatisticName = "HighScore",
                Value = score
            }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request,OnLeaderboardUpdate,OnError);
    }

    private void OnLeaderboardUpdate(UpdatePlayerStatisticsResult request)
    {
        Debug.Log("Leaderboard Updated!");
        //获得Leaderboard数据
        GetLeaderboardData(null);
    }

    public void GetLeaderboardData(Action onCompleted)
    {
        var request = new GetLeaderboardRequest();
        request.StatisticName = "HighScore";
        request.StartPosition = 0;
        request.MaxResultsCount = 6;
        onLeaderboardCompleted = onCompleted;
        PlayFabClientAPI.GetLeaderboard(request,OnGetLeaderboard,OnError);
    }

    private void OnGetLeaderboard(GetLeaderboardResult request)
    {
        scoreList = new List<int>();
        nameList = new List<string>();
        foreach (var item in request.Leaderboard)
        {
            Debug.Log(item.Position + "  " + item.DisplayName + "  " + item.StatValue);
            scoreList.Add(item.StatValue);
            nameList.Add(item.DisplayName);
        }
        if (onLeaderboardCompleted != null)
        {
            onLeaderboardCompleted.Invoke();
            onLeaderboardCompleted = null;
        }
    }
    #endregion

    /// <summary>
    /// 更新服务器名字
    /// </summary>
    /// <param name="name">名字</param>
    public void SubmitName(string name)
    {
        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = name
        };
        PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnDisplayNameUpdate, OnError);
    }

    private void OnDisplayNameUpdate(UpdateUserTitleDisplayNameResult request)
    {
        playerName = request.DisplayName;
        Debug.Log("DisplayName Updated" + playerName);
    }

    private void OnError(PlayFabError error)
    {

        Debug.Log("ERROR!");
        Debug.Log(error.GenerateErrorReport());
    }
}
