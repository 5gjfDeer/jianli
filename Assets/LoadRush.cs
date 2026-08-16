using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadRush : MonoBehaviour
{
    public GameObject player;
    public Material newMat;

    private GameObject prefabRush;

    void Start()
    {
        ABMgr.Instance.ClearAB();
        ABMgr.Instance.LoadResAsync<GameObject>("loading_ui", "RushParticle", (rushObj) => {
            if (rushObj != null)
            {
                prefabRush = rushObj;
                ILRuntimeMgr.Instance.StartILRuntime(() => {
                    //ILRuntime相关内容加载结束 就可以执行游戏逻辑了
                    Debug.Log("游戏初始化完毕");
                    if (ILRuntimeMgr.Instance.appDomain != null)
                    {
                        ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.ILRuntimeMain", "LoadShift", null, player, prefabRush);
                        GameObject.Find("Frog/RushParticle(Clone)(Clone)").GetComponent<ParticleSystemRenderer>().material = newMat;
                    }
                }, (info) => {
                    Debug.Log(info);
                });

            }
            else
                Debug.Log("错误，未找到预制体");
        });


    }


}
