using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    Canvas gameOver;
    [SerializeField] GameObject healthDisplayer;
    public int hp = 3;
    public int maxHp = 3;
    public SpriteRenderer playerSr;
    public PlayerMovement playerMovement;
    public Rigidbody2D playerPhysics;
    public Animator anim;
    audioManager audio;

    void Awake()
    {

        if (persistData.Instance != null)
        {
            hp = persistData.Instance.playerHP;
            maxHp = persistData.Instance.playerMaxHP;
        }
        else
        {
            hp = maxHp; 
        }

        healthDisplayer = GameObject.Find("Health Display");

    }

    void Start()
    {
        audio = GameObject.FindGameObjectWithTag("Audio").GetComponent<audioManager>();
        gameOver = GameObject.FindGameObjectWithTag("Over").GetComponent<Canvas>();
    }


    public void TakeDamage(int amount, Vector2 damageSource)
    {
        hp -= amount;
        anim.SetTrigger("takeDamage");

          Vector2 knockbackDirection = (transform.position - (Vector3)damageSource).normalized;
    float knockbackForce = 9f; // Adjust as needed

    // Apply force
    Rigidbody2D rb = GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.velocity = Vector2.zero; 
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
    }
        if(hp <=0)
        {
            audio.playSFX(audio.Death);
            playerMovement.enabled = false;
             playerPhysics.constraints = RigidbodyConstraints2D.FreezeAll;
            healthDisplayer.SetActive(false);
            anim.SetBool("noHealth", true);
        }
    }

    public void IncreaseMaxHP(int amount)
    {
    maxHp += amount;
    hp = maxHp; 

     if (persistData.Instance != null)
        {
         persistData.Instance.playerHP = hp;
         persistData.Instance.playerMaxHP = maxHp;
        

    }

}

    public void OnDeathAnimationEnd()
    {
    
     playerSr.enabled = false;

    if (gameOver != null)
    {
        gameOver.enabled = true;
    }
    else
    {
        Debug.LogError("GameOver Canvas not found or has been destroyed.");
    }
    }
}
