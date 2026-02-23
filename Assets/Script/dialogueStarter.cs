using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueSystemWithText;
using System;

public class dialogueStarter : MonoBehaviour
{
    private bool playerInRange = false;
    private bool dialogueDone = true;
    [SerializeField] private DialogueUIController _dialogueUIController;
    [SerializeField] private GameObject keyPrompt;
    private Canvas canvas;

    void Start()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && dialogueDone)
        {
            playerInRange = true;
            keyPrompt.SetActive(playerInRange);

        }
    }

     void OnTriggerExit2D(Collider2D collision) 
     {
     if (collision.CompareTag("Player") && dialogueDone)
        {
            playerInRange = false;
            keyPrompt.SetActive(playerInRange);
        }   
    }
    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && dialogueDone)
        {
            _dialogueUIController.ShowDialogueUI();
        }
    }
    public void dialoguefinish()
    {
        keyPrompt.SetActive(false);
        dialogueDone = false;
    }
}
