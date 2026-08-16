using System;
using System.Collections.Generic;
using UnityEngine;

namespace HotFix_Project
{
    public class ILRuntimeMain
    {
        /// <summary>
        /// 热更新主程序入口
        /// </summary>
        public static void StartILRuntime()
        {
            //把逻辑丢给热更新这边
            Debug.Log("热更逻辑执行");
            System.Console.WriteLine("进入RunTest函数");
        }
        /// <summary>
        /// 加载冲刺
        /// </summary>
        public static void LoadShift(GameObject frog,GameObject rushPar)
        {
            GameObject rush = UnityEngine.Object.Instantiate(rushPar);
            rush.transform.SetParent(frog.transform);
            rush.transform.localPosition = Vector3.down;
            rush.transform.localRotation = Quaternion.identity;
            ParticleSystem ps = rush.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Stop();
                Debug.Log("冲刺预制体");
            }
        }

        public static void RunShift(GameObject frog,GameObject rush)
        {
            Debug.Log("运行冲刺");
            //数值可更改
            Rigidbody2D rb2d = frog.GetComponent<Rigidbody2D>();
            if (rb2d != null)
            {
                float rushForce = 12f;
                rb2d.velocity = Vector2.up * rushForce;
                rb2d.drag = 0.5f;
            }
            rush.GetComponent<ParticleSystem>()?.Play();
            Debug.Log("运行冲刺1");

        }

        public static void StopShift(GameObject frog, GameObject rush)
        {
            Debug.Log("开始恢复");
            if (frog == null || rush == null) return;
            Debug.Log("开始恢复2");
            Rigidbody2D rb2d = frog.GetComponent<Rigidbody2D>();
            if (rb2d != null)
            {
                rb2d.drag = 0f;
                rb2d.velocity = Vector2.zero;
                Debug.Log("开始恢复3");
            }

            rush.GetComponent<ParticleSystem>()?.Stop();
        }
    }
}
