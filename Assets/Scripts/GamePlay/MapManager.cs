using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    public float offsetY;
    public List<GameObject> terrainObject;
    private GameObject speanObject;
    private int lastIndex;

    private static MapManager _instans;
    public static MapManager Instans
    {
        get {
            return _instans;
        }
    }

    private void OnEnable()
    {
        EventHandler.GetPointEvent += OnGetPointEvent;
    }

    private void OnDisable()
    {
        EventHandler.GetPointEvent -= OnGetPointEvent;
    }

    private void OnGetPointEvent(int obj)
    {
        CheckPosition();
    }

    private void Awake()
    {
        _instans = this;
    }

    private void Start()
    {
        CheckPosition();
    }

    public void CheckPosition()
    {
        if (transform.position.y - Camera.main.transform.position.y < offsetY / 2)
        {
            transform.position = new Vector3(0, Camera.main.transform.position.y + offsetY, 0);
            SpaneTerroin();
        }
    }

    private void SpaneTerroin()
    {
        int randonIndex;
        do {
            randonIndex = Random.Range(0, terrainObject.Count);
        }while (randonIndex == lastIndex);
        speanObject = terrainObject[randonIndex];
        lastIndex = randonIndex;
        GameObject gound = Instantiate(speanObject,transform.position,Quaternion.identity );
        if (randonIndex == 3)
        {
            ABMgr.Instance.LoadResAsync<GameObject>("loading_ui", "st", (stObj) => {
                if (stObj != null)
                {
                    Debug.Log(randonIndex);
                    if (ILRuntimeMgr.Instance.appDomain != null) 
                    { 
                        ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.ILRuntimeMain", "LoadShift", null, gound, stObj);
                    }
                }
                else
                    Debug.Log("¥ÌŒÛ£¨Œ¥’“µΩ‘§÷∆ÃÂ");
            });
        }
    }
}
