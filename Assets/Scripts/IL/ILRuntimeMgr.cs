using ILRuntime.Mono.Cecil.Pdb;
using ILRuntime.Runtime;
using ILRuntime.Runtime.Enviorment;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

public class ILRuntimeMgr:SingletonAutoMono<ILRuntimeMgr>
{
    public AppDomain appDomain;
    //dll和pdd文件的流对象
    private MemoryStream dllStream;
    private MemoryStream pdbStream;
    //是否已经加载了对应的dll和pdb文件
    private bool isStart = false;
    private bool isDebug = false;
    //加载dll和pdd文件
    public void StartILRuntime(UnityAction callBack,UnityAction<string> infoCallBack)
    {
        if (!isStart)
        {

            isStart = true;
            //初始化AppDomain
            appDomain = new AppDomain(ILRuntimeJITFlags.JITOnDemand);
            infoCallBack("开始更新dll文件");
            //加载对应的pdb文件和dll文件
            //通过AB包管理器 异步加载DLL文件信息
            ABMgr.Instance.LoadResAsync<TextAsset>("res_dll","HotFix_Project.dll",(dll)=> {
                infoCallBack("开始更新pdb文件");
                //异步加载完dll后再去加载pdb文件 加载结束后再使用他们来初始化
                ABMgr.Instance.LoadResAsync<TextAsset>("res_dll", "HotFix_Project.pdb", (pdb) => {
                    //根据加载的文本信息 初始化 对应的两个流对象
                    dllStream = new MemoryStream(dll.bytes);
                    pdbStream = new MemoryStream(pdb.bytes);
                    //初始化相关的操作
                    infoCallBack("开始初始化我们的ILRuntime");
                    appDomain.LoadAssembly(dllStream,pdbStream,new PdbReaderProvider());

                    InitILRuntime();

                    if (isDebug)
                    {
                        infoCallBack("等待IDE接入开启调试");
                        StartCoroutine(WaitDebugger(callBack));
                    }
                    else
                    {
                        //加载结束，把逻辑交给外部继续
                        infoCallBack("初始化结束");
                        callBack?.Invoke();
                    }
                });

            });
            Debug.Log("加载");
        }
    }

    private void InitILRuntime()
    {
        //如果想用unity自带的性能调试窗口调试ILRuntime相关内容就需要加入该行代码
        //给 ILRuntime 的热更虚拟机绑定Unity 主线程 ID
#if DEBUG && (UNITY_EDITOR || UNITY_ANDROID || UNITY_IPHONE)
        //由于Unity的Profiler接口只允许在主线程使用，为了避免出异常，需要告诉ILRuntime主线程的线程ID才能正确将函数运行耗时报告给Profiler
        appDomain.UnityMainThreadID = System.Threading.Thread.CurrentThread.ManagedThreadId;
#endif
        //这里做一些ILRuntime的注册，HelloWorld示例暂时没有需要注册的
    }

    IEnumerator WaitDebugger(UnityAction callBack)
    {
        while (!appDomain.DebugService.IsDebuggerAttached)
        {
            yield return null;
        }
        yield return new WaitForSeconds(1f);
        callBack?.Invoke();
    }

    //卸载对应文件
    public void StopILRuntime()
    {
        if (dllStream != null)
            dllStream.Close();
        if (pdbStream != null)
            pdbStream.Close();
        dllStream = null;
        pdbStream = null;
        appDomain = null;

        isStart = false;
    }
}
