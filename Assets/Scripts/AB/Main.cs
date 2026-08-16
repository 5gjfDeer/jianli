using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //显示加载界面 进行资源和代码的热更新
        ABMgr.Instance.LoadResAsync<GameObject>("loading_ui", "LoadingPanel",(panelObj)=> {
            //只需要去设置加载界面相关的内容
            GameObject canvasObj = GameObject.Find("Canvas");
            panelObj.transform.SetParent(canvasObj.transform,false);

            //在Ab包更新之前可以先把AB包管理器的记录相关Ab包q
            ABMgr.Instance.ClearAB();

            //获取面板脚本 执行AB包相关更新
            LoadingPanel panel = panelObj.GetComponent<LoadingPanel>();
            panel.BeginUpdaate();
        });
    }

}
