using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForword : MonoBehaviour
{
    public float speed;
    public float diff;
    public int dir;
    private Vector2 startPos;

    private void Start()
    {
        startPos = transform.position;
        transform.localScale = new Vector3(dir,1,1);
    }

    private void Update()
    {
        if (Mathf.Abs(startPos.x - transform.position.x) > diff)
            Destroy(gameObject);
        Move();
    }

    void Move()
    {
        transform.position += transform.right * speed * dir * Time.deltaTime;
    }
}
