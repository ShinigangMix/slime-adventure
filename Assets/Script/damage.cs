using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class damage : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject player;
    public int damageValue = 2;
    audioManager audio;
    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
        audio = GameObject.FindGameObjectWithTag("Audio").GetComponent<audioManager>();

    }

    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            audio.playSFX(audio.Damage);
            playerHealth.TakeDamage(damageValue, transform.position); 
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Boss2")
        {
            audio.PlayVictory();
            playerHealth.TakeDamage(damageValue, transform.position); 
        }
    }
}
