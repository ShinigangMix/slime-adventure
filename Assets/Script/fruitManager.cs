using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class fruitManager : MonoBehaviour
{
    public int fruitCount;
    public TextMeshProUGUI fruitText;
    void Start()
    {
        
    }


    void Update()
    {
        fruitText.text = fruitCount.ToString();
    }

    
}
