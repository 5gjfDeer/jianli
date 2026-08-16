using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spaner : MonoBehaviour
{
    public List<GameObject> speanerObject;
    public int direction;
    private void Start()
    {
        InvokeRepeating("Spane",0.2f,Random.Range(5f,7f));
    }

    private void Spane()
    {
        int index = Random.Range(0,speanerObject.Count);
        GameObject target = Instantiate(speanerObject[index],transform.position,Quaternion.identity,transform);
        target.GetComponent<MoveForword>().dir = direction;
    }
}
