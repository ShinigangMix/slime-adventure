using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class persistData : MonoBehaviour
{
    public static persistData Instance { get; private set; }

    public int playerHP = 3; // Store the player's HP here
    public int playerMaxHP = 3; // Store the player's max HP here

    private void Awake()
    {
        // Ensure only one instance of this object exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
    }

    public void ResetPlayerHP()
    {
    playerHP = playerMaxHP;
    }

    public void newGame()
    {
    playerHP = 3; 
    playerMaxHP = 3; 
    }
}
