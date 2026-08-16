using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class network : MonoBehaviour
{
    private void Awake()
    {
        StartCoroutine(CheckNetworkConnection());
    }

    IEnumerator CheckNetworkConnection()
    {
        using (UnityWebRequest www = UnityWebRequest.Get("http://www.example.com"))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Network connection failed.");
            }
            else
            {
                Debug.Log("Network connection successful.");
            }
        }
    }
}
