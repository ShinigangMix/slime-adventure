using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class credit : MonoBehaviour
{
    public float scrollSpeed = 40f;
    public float accelerationMultiplier = 3f; // Speed multiplier when holding space
    GameObject creditobject;
    private RectTransform rect;
    private Vector2 startPosition;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        startPosition = rect.anchoredPosition;
        creditobject = GameObject.FindGameObjectWithTag("credit");
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Tab))
        {
            ResetCredits();
            return;
        }
        
        float currentSpeed = Input.GetKey(KeyCode.Space) ? scrollSpeed * accelerationMultiplier : scrollSpeed;
        rect.anchoredPosition += new Vector2(0, currentSpeed * Time.deltaTime);
    }

    public void ResetCredits()
    {
        rect.anchoredPosition = startPosition;
        creditobject.SetActive(false);
    }
}
