using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject frog;
    public float offsetY;
    public float zoomBase;

    private float ratio;
    private void Start()
    {
        ratio = (float)Screen.height / Screen.width;
        //Debug.Log(ratio);
        Camera.main.orthographicSize = zoomBase * ratio * 0.5f;
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, frog.transform.position.y + offsetY,transform.position.z);
    }
}
