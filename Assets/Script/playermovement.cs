using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D body;
    Animator anim;
    public static PlayerMovement instance;

    [SerializeField] float speed;
    [SerializeField] float jumpingPower;
    

    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask ground2Layer;
    public fruitManager fm;
    audioManager audio;

    float minJumpPower = 6f;   // Minimum jump force
    float maxJumpPower = 9f;  // Maximum jump force
    float chargeRate = 6f;    // How fast the jump power increases
    private bool swordGot = true;
    public GameObject sceneManager;
    public GameObject playerHealth;
    public GameObject healthDisplayer;
    PlayerHealth playerHealthScript;
    private float currentJumpPower;
    private bool isChargingJump, wasGrounded;
    private int heartNumber;

    bool grounded;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sceneManager = GameObject.FindWithTag("sceneManager");
        playerHealth = GameObject.FindWithTag("Player");
        fm = sceneManager.GetComponent<fruitManager>();
        playerHealthScript = playerHealth.GetComponent<PlayerHealth>();
        healthDisplayer = GameObject.FindWithTag("health");
        audio = GameObject.FindGameObjectWithTag("Audio").GetComponent<audioManager>();
    }

    // void Awake()
    // {
    //     if(instance != null && instance != this){
    //         Destroy(gameObject);
    //         return;
    //     }
    //     instance = this;
    //     DontDestroyOnLoad(this.gameObject);
    // }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

    bool currentlyGrounded = IsGrounded();

    if (currentlyGrounded && !wasGrounded) // If player just landed
    {
        audio.playSFX(audio.Land);
        anim.ResetTrigger("jumpStart");
    }

    wasGrounded = currentlyGrounded; // Update for next frame

        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        anim.SetBool("isWalking", horizontalInput != 0);
        anim.SetBool("isGrounded", IsGrounded());

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            
            anim.SetBool("isJump", IsGrounded());
            isChargingJump = true;
            currentJumpPower = minJumpPower;
        }

        if (Input.GetKey(KeyCode.Space) && isChargingJump)
        {
            currentJumpPower += chargeRate * Time.deltaTime;
            currentJumpPower = Mathf.Clamp(currentJumpPower, minJumpPower, maxJumpPower);
        }

        if (Input.GetKeyUp(KeyCode.Space) && isChargingJump)
        {   
            audio.playSFX(audio.Jump);
            isChargingJump = false; 
            anim.SetTrigger("jumpStart");
            Jump();
        }
    }

    void Jump()
    {
        
        body.velocity = new Vector2(body.velocity.x, currentJumpPower);
        anim.SetBool("isJump", false);
        anim.SetTrigger("jumpStart");
    }

    bool IsGrounded()
    {
        // Combine both ground layers using bitwise OR (|)
        int combinedLayerMask = groundLayer | ground2Layer;
        return Physics2D.OverlapCircle(groundCheck.position, 0.1f, combinedLayerMask);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("platform"))
        {
            transform.parent = collision.transform; // Attach player to platform
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("platform"))
        {
            transform.parent = null; // Detach player when leaving platform
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("fruit"))
        {
            audio.playSFX(audio.Coin);
            Destroy(collision.gameObject);
            fm.fruitCount++;
        }
        if (collision.gameObject.CompareTag("sword") && swordGot)
        {
            audio.playSFX(audio.Coin);
            swordGot = false;
            fm.fruitCount += 500;
        }
        if (collision.gameObject.CompareTag("heartCollect"))
        {
            audio.playSFX(audio.Coin);
            heartNumber = persistData.Instance.playerMaxHP;
            Destroy(collision.gameObject);
            heartNumber += 1;
            playerHealthScript.IncreaseMaxHP(1);
            EnableHeart(heartNumber);
        }
    }

    public void increaseHeart()
    {
        if(fm.fruitCount >= 50)
        {
            heartNumber = persistData.Instance.playerMaxHP;
            heartNumber += 1;
            playerHealthScript.IncreaseMaxHP(1);
            EnableHeart(heartNumber);
        }
    }

    void EnableHeart(int n)
    {
   
    Transform[] allChildren = healthDisplayer.GetComponentsInChildren<Transform>(true);

    foreach (Transform child in allChildren)
    {

        if (child.CompareTag("heart" + n)) 
        {
            child.gameObject.SetActive(true); 
            break; 
        }
    }
}
}
