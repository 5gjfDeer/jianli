using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager instance;

    private CanvasGroup canvasGroup;
    public float scaler;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
        DontDestroyOnLoad(gameObject);

    }

    private void Start()
    {
        StartCoroutine(Fade(0));
    }

    public void Transition(string sceneName)
    {
        StartCoroutine(TransitionToScene(sceneName));
        Time.timeScale = 1;
    }

    private IEnumerator TransitionToScene(string sceneName)
    {
        yield return Fade(1);
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return Fade(0);
    }


    /// <summary>
    /// 渐变
    /// </summary>
    /// <param name="amount">1是黑0是透明</param>
    /// <returns></returns>
    private IEnumerator Fade(int amount)
    {
        canvasGroup.blocksRaycasts = true;
        while (Mathf.Abs(canvasGroup.alpha - amount) > 0.03f)
        {
            switch (amount)
            {
                case 0:
                    canvasGroup.alpha -= Time.deltaTime * scaler;
                    break;
                case 1:
                    canvasGroup.alpha += Time.deltaTime * scaler;
                    break;
            }
            yield return null;
        }
        canvasGroup.blocksRaycasts = false;
    }
}
