using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private enum Direction {
        Up, Right, Left
    }

    private bool isInTrigger = false;
    private Direction dir;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private PlayerInput playerInput;
    private BoxCollider2D coll;

    [Header("得分")]
    public int stepPoint;
    private int pointRcsilt;
    [Header("跳跃")]
    public float jumpDistance;
    [Header("冲刺")]
    private bool isShift = false;
    //public GameObject Effect;

    private float moveDistance;
    private Vector2 destinetion;
    private Vector2 touchPostition;

    private bool buttonHold;
    private bool isJump;
    private bool canJump;
    private bool isDead;

    //碰撞检测的物体
    private RaycastHit2D[] result = new RaycastHit2D[2];

    [Header("方向指示")]
    public SpriteRenderer signRenderer;
    public Sprite upSign;
    public Sprite leftSign;
    public Sprite rightSign;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>();
        coll = GetComponent<BoxCollider2D>();
        //Effect.GetComponent<ParticleSystem>().Play();
    }

    private void OnEnable()
    {
        playerInput.enabled = true;
        EventHandler.GameOverEvent += DisableInput;
    }

    private void OnDisable()
    {
        EventHandler.GameOverEvent -= DisableInput;
    }

    private void Update()
    {
        if (canJump)
        {
            TriggerJump();
        }
    }

    private void FixedUpdate()
    {
        if (isJump && !isShift)
            rb.position = Vector2.Lerp(transform.position, destinetion, 0.134f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ShiftProp"))
        {
            isInTrigger = true;
            // 只在进入时执行一次逻辑
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("ShiftProp"))
        {
            isInTrigger = false;
        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        bool inWater = true;
        if ((collision.CompareTag("Border") || collision.CompareTag("Car") ) && !isShift)
        {
            Debug.Log("Game,Over!");
            isDead = true;
        }
        else
        {
            if (collision.CompareTag("Obstacle") && !isJump)
            {
                Debug.Log("Game,Over!");
                isDead = true;
            }
            if (collision.CompareTag("Water") && !isJump)
            {
                Physics2D.RaycastNonAlloc(transform.position + Vector3.up * 0.1f, Vector2.zero, result);
                foreach (var hit in result)
                {
                    if (hit.collider == null) continue;
                    if (hit.collider.tag == "Wood")
                    {
                        //青蛙跟木头放一起
                        transform.SetParent(hit.collider.transform);
                        inWater = false;
                    }
                }
                //没有木板就Gameover
                if (inWater && !isJump)
                {
                    Debug.Log("Dead");
                    isDead = true;
                }
            }
            //冲刺相关脚本
            if (collision.CompareTag("ShiftProp") && !isJump && isInTrigger)
            {
                TriggerShift();
                GameObject prefabRush = transform.Find("RushParticle(Clone)(Clone)").gameObject;
                Debug.Log("找到粒子预制体");
                if (ILRuntimeMgr.Instance.appDomain != null)
                    ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.ILRuntimeMain", "RunShift", null, this.gameObject, prefabRush);
                //执行跳跃
                pointRcsilt += 30;
                Destroy(collision.gameObject);
                isInTrigger = false;
            }
        }
        if (isDead)
        {
            //广播通知游戏结束
            EventHandler.CallGameOverEvent();
            coll.enabled = false;
        }
    }

    #region INPUT 输入回调函数
    public void Jump(InputAction.CallbackContext context)
    {
        //TODO:执行跳跃，设置跳跃距离，记录分数，播放音效，运行动画
        if (context.performed && !isJump)
        {
            moveDistance = jumpDistance;
            //执行跳跃
            canJump = true;
            if (dir == Direction.Up)
            {
                pointRcsilt += stepPoint;
            }
        }
    }

    public void LongJump(InputAction.CallbackContext context)
    {
        if (!isJump)
        {
            if (context.performed)
            {
                moveDistance = jumpDistance * 2;
                buttonHold = true;
                signRenderer.gameObject.SetActive(true);
            }

            if (context.canceled && buttonHold)
            {
                //中断
                if (dir == Direction.Up)
                {
                    pointRcsilt += stepPoint * 2;
                }
                buttonHold = false;
                canJump = true;
                signRenderer.gameObject.SetActive(false);
            }
        }
    }

    public void GetTouchPosition(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            touchPostition = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());

            var offset = ((Vector3)touchPostition - transform.position).normalized;
            if (Mathf.Abs(offset.x) <= 0.7f)
            {
                dir = Direction.Up;
                signRenderer.sprite = upSign;
            }
            else if (offset.x < 0f)
            {
                dir = Direction.Left;
                if (transform.localScale.x == -1)
                    signRenderer.sprite = rightSign;
                else
                    signRenderer.sprite = leftSign;
            }
            else
            {
                dir = Direction.Right;
                if (transform.localScale.x == -1)
                    signRenderer.sprite = leftSign;
                else
                    signRenderer.sprite = rightSign;
            }
        }
    }
    #endregion

    /// <summary>
    /// 触发执行跳跃动画
    /// </summary>
    private void TriggerJump()
    {
        //TODO:获取运动方向播放动画
        canJump = false;
        anim.SetTrigger("Jump");
        switch (dir)
        {
            case Direction.Up:
                //TODO:切换左右方向的动画
                anim.SetBool("isSides", false);
                destinetion = new Vector2(transform.position.x, transform.position.y + moveDistance);
                transform.localScale = Vector3.one;
                break;
            case Direction.Left:
                anim.SetBool("isSides", true);
                destinetion = new Vector2(transform.position.x - moveDistance, transform.position.y);
                transform.localScale = Vector3.one;
                break;
            case Direction.Right:
                anim.SetBool("isSides", true);
                destinetion = new Vector2(transform.position.x + moveDistance, transform.position.y);
                transform.localScale = new Vector3(-1, 1, 1);
                break;
        }
    }

    private void TriggerShift()
    {
        //TODO:获取运动方向播放动画
        canJump = false;
        isShift = true;
        anim.SetTrigger("Shift");
    }


    #region Animtaion Event
    public void JumpAnimationEvent()
    {
        //改变状态
        isJump = true;
        sr.sortingLayerName = "Front";
        transform.SetParent(null);
        Debug.Log(dir);
    }

    public void FinishJumpAnimationEvent()
    {
        //改变状态
        isJump = false;
        sr.sortingLayerName = "Middle";
        if (dir == Direction.Up && !isDead)
        {
            //TODO:得分并触发地图检查
            EventHandler.CallGetPointEvent(pointRcsilt);
        }
    }

    public void StopShift()
    {
        isShift = false;
        GameObject prefabRush = transform.Find("RushParticle(Clone)(Clone)").gameObject;
        if (ILRuntimeMgr.Instance.appDomain != null)
        {
            ILRuntimeMgr.Instance.appDomain.Invoke("HotFix_Project.ILRuntimeMain", "StopShift", null, this.gameObject, prefabRush);
            Debug.Log("执行停止");

        }
    }

    #endregion

    private void DisableInput()
    {
        playerInput.enabled = false;
    }
}
