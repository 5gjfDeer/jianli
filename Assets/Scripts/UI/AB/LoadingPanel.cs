using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using ILRuntime.CLR.TypeSystem;
using ILRuntime.CLR.Method;
using UnityEngine.Networking;

public class LoadingPanel : MonoBehaviour
{
    //进度条
    public Image imagePro;
    //当前加载信息声明
    public Text txtInfo;

    private const string ServerUrl = "http://192.168.151.146";
    private const int PingTimeout = 3;
    // Start is called before the first frame update
    void Start()
    {
        imagePro.rectTransform.sizeDelta = new Vector2(0,100);
        txtInfo.text = "资源加载中";
        StartCoroutine(CheckNetworkAndStartLoad());
    }

    /// <summary>
    /// 网络检测入口协程
    /// </summary>
    IEnumerator CheckNetworkAndStartLoad()
    {
        txtInfo.text = "正在检测网络...";
        bool canConnectServer = false;

        using (UnityWebRequest request = UnityWebRequest.Get(ServerUrl))
        {
            request.timeout = PingTimeout;  
            yield return request.SendWebRequest();

            //没有网络错误、请求成功 → 服务器连通
            if (request.result == UnityWebRequest.Result.Success)
            {
                canConnectServer = true;
            }
        }

        if (!canConnectServer)
        {
            txtInfo.text = "无法连接资源服务器，进入离线模式";
            yield return new WaitForSeconds(0.8f);
            StartLocalResourceLoad();
            yield break;
        }
    }


    //第一:需要去更新资源服务器上AB包
        public void BeginUpdaate()
        {
            //第一个委托是AB包下载跟新结束后，处理逻辑
            //第二个委托用于更新加载信息的
            ABUpdateMgr.Instance.CheckUpdate(ABUpdateOverDoSomthing,(info)=> {
                txtInfo.text = info;
            },(nowNum,maxNum)=>
            {
                imagePro.rectTransform.sizeDelta = new Vector2(nowNum / maxNum * 1152, 100);
            });

        }
        //第二:AB包更新完毕后 需要去处理ILRuntime初始化相关的逻辑
        public void ABUpdateOverDoSomthing(bool isOver)
        { 
            if (!isOver)
            {
                txtInfo.text = "AB包加载更新出错，请检查网络连接或联系服务商";
                return;
            }
            txtInfo.text = "资源加载结束";
            ILRuntimeMgr.Instance.StartILRuntime(()=> {
                ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.InstanceClass", "StaticFunTest", null, null);
                //ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.InstanceClass", "StaticFunTest", null, null);
                //跳转到主界面
                SceneManager.LoadSceneAsync("Title");
            },(info)=> {
                txtInfo.text = info;
            });
        }

    void StartLocalResourceLoad()
    {
        txtInfo.text = "初始化游戏运行环境...";
        ILRuntimeMgr.Instance.StartILRuntime(() =>
        {
            //执行热修复静态入口方法
            ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.InstanceClass", "StaticFunTest", null, null);
            //跳转标题场景
            SceneManager.LoadSceneAsync("Title");
        },
        (info) =>
        {
            txtInfo.text = info;
        });
    }
}
