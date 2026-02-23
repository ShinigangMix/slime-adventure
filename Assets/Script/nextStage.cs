using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class nextStage : MonoBehaviour
{
    Canvas victoryCanvas;
    public GameObject sm;
    public fruitManager fm;
    public int hello;
    public TextMeshProUGUI fruitText;

    audioManager audio;
    void Start()
    {
        victoryCanvas = GameObject.FindGameObjectWithTag("stageFinish").GetComponent<Canvas>();
        sm = GameObject.FindGameObjectWithTag("sceneManager");
        fm = sm.GetComponent<fruitManager>();
        audio = GameObject.FindGameObjectWithTag("Audio").GetComponent<audioManager>();
    }

    void Update()
    {
        if (fm != null && fruitText != null)
        {
            fruitText.text = fm.fruitCount.ToString();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            audio.PlayVictory();
            victoryCanvas.enabled = true;
            Time.timeScale = 0;
        }

    }

    public void finalVictory()
    {
        victoryCanvas.enabled = true;
        Time.timeScale = 0;
    }

    public void nextLevel()
    {
        Time.timeScale = 1;
        victoryCanvas.enabled = false;
        if (SceneManager.GetActiveScene().name == "GreenForest")
        {
            SceneManager.LoadScene("Swamp");
        }
        if (SceneManager.GetActiveScene().name == "MushroomScene")
        {
            SceneManager.LoadScene("GreenForest");
        }
    }

    public void home()
    {
        SceneManager.LoadScene("title");
    }

    public void playAgain()
    {
        Time.timeScale = 1;
        victoryCanvas.enabled = false;
        SceneManager.LoadScene("MushroomScene");
        fm.fruitCount = 0;
    }
}



