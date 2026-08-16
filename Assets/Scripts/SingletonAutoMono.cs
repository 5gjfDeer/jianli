using UnityEngine;

/// <summary>
/// 自动挂载 MonoBehaviour 单例基类
/// </summary>
public class SingletonAutoMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                // 场景中查找对象
                _instance = Object.FindObjectOfType<T>();
                if (_instance == null)
                {
                    // 找不到就自动创建物体并挂载脚本
                    GameObject obj = new GameObject(typeof(T).Name);
                    _instance = obj.AddComponent<T>();
                }
            }
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        // 单例去重
        if (_instance == null)
        {
            _instance = this as T;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
}