using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueSystemWithText;

public class swampEvents : MonoBehaviour
{
    [SerializeField] private DialogueUIController event1;
    [SerializeField] private DialogueUIController event2;
    [SerializeField] private DialogueUIController event3;
    [SerializeField] GameObject boss, boss2;

    void Start()
    {
        boss = GameObject.FindGameObjectWithTag("Boss");
        boss2 = GameObject.FindGameObjectWithTag("Boss2");
    }

    
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("firstEvent"))
        {
            event1.ShowDialogueUI();
            Destroy(collision);
        }
        if (collision.CompareTag("secondEvent"))
        {
            event2.ShowDialogueUI();
            Destroy(collision);
        }
        if (collision.CompareTag("thirdEvent"))
        {
            event3.ShowDialogueUI();
            Destroy(collision);
        }
    }


    public void ReleaseBoss()
    {
        boss.GetComponent<Animator>().enabled = true;
        boss.GetComponent<BossLogic>().enabled = true;
    }

    public void ReleaseBoss2()
    {
        boss2.GetComponent<Animator>().enabled = true;
        boss2.GetComponent<BossLogic>().enabled = true;
    }
}
