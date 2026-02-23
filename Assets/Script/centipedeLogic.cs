using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class centipedeLogic : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    private Vector3 target;
    private bool isMoving = false;

    Animator anim;
    SpriteRenderer sprite;

    void Start()
    {
        target = pointA.position;
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        anim.SetTrigger("charge");
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, target) < 0.1f)
            {
                StopMovement(); // Stop and trigger animation at destination
                target = (target == pointA.position) ? pointB.position : pointA.position;
            }
        }
    }

    void StopMovement()
    {
        isMoving = false;
        anim.SetBool("isMoving", false);
        anim.SetTrigger("charge"); // Triggers charge animation before next move
        sprite.flipX = !sprite.flipX;
    }

    void centipedeMove()
    {
        isMoving = true;
        anim.ResetTrigger("charge");
        anim.SetBool("isMoving", true);
        
    }
}
