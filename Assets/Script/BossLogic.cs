using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossLogic : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform player;
    public float speed = 2f;
    private bool isRotated;
    Animator anim;

    void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            if (player == null)
            {
                Debug.LogError("Player not found! Make sure the player has the correct tag.");
            }
        }
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;
        
        // Move towards the player's position but only on the x-axis
        transform.position = Vector3.MoveTowards(transform.position, new Vector3(player.position.x, transform.position.y, transform.position.z), speed * Time.deltaTime);
        
        // Flip boss based on player position
        float direction = player.position.x - transform.position.x;
        if (direction > 0)
        {
            isRotated = false;
        }
        else
        {
            isRotated = true;
        }
        
        float targetYRotation = isRotated ? 0 : -200f;
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, targetYRotation, transform.rotation.eulerAngles.z);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("bossKiller"))
        {
            speed = 0.2f;
            anim.SetTrigger("death");
        }
    }

    public void bossDead()
    {
        Destroy(gameObject);
    }

}
