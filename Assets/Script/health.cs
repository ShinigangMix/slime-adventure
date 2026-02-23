using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class health : MonoBehaviour
{
    public int hp;
    public int maxHp;
    public Sprite fullHeart;
    public Sprite emptyHeart;
    Image placeholder, placeholder2;
      private List<Image> hearts = new List<Image>();
    
    public PlayerHealth playerHealth;
    void Start()
    {
        Image[] allImages = Resources.FindObjectsOfTypeAll<Image>();

        foreach (Image img in allImages)
        {
            if (img.CompareTag("heart1") || img.CompareTag("heart2") || img.CompareTag("heart3") ||
                img.CompareTag("heart4") || img.CompareTag("heart5") || img.CompareTag("heart6"))
            {
                hearts.Add(img);
            }
        }

        hearts.Sort((a, b) => string.Compare(a.tag, b.tag));

    }

    // Update is called once per frame
    void Update()
    {
        hp = playerHealth.hp;
        maxHp = playerHealth.maxHp;
        for (int i = 0; i < hearts.Count; i++)
        {
            if(i < hp)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
            if(i < maxHp)
            {
                hearts[i].enabled = true;
            }
            else
            {
                hearts[i].enabled = false;
            }
             hearts[i].enabled = (i < maxHp);
        }
    }
}
