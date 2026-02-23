using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
     public float speed = 5f;
    public int damage = 1;

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);  // Moves forward
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))  // Check if it hits the player
        {
            other.GetComponent<PlayerHealth>()?.TakeDamage(damage, transform.position);
            Destroy(gameObject); // Destroy bullet
        }
        else
        {
           Destroy(gameObject);  
        }
    }
}
