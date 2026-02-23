using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pauser : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] GameObject barrier;
    private PlayerMovement playermovement;
    private Rigidbody2D rb;
    void Start()
    {
         player = GameObject.FindWithTag("Player");
         playermovement = player.GetComponent<PlayerMovement>();
         rb = player.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void pause()
    {
        player.GetComponent<PlayerMovement>().enabled = false;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX;
    }

    public void resume()
    {
        player.GetComponent<PlayerMovement>().enabled = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void release()
    {
        barrier.SetActive(false);
    }

}
