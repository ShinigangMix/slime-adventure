using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    [SerializeField]GameObject startButton;
    [SerializeField]GameObject levelButton;
    [SerializeField]GameObject creditScreen;
    void Start()
    {
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void start()
    {
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("MushroomScene");
    }

    public void credit()
    {
        creditScreen.SetActive(true); 
    }

    public void quit()
    {
         Application.Quit();
    }

    public void showLevels()
    {

        levelButton.SetActive(true); 
        startButton.SetActive(false); 

    }

    public void goBack()
    {

        levelButton.SetActive(false);
        startButton.SetActive(true); 

        
    }

    public void level1()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MushroomScene");
    }

    public void level2()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GreenForest");
    }

    public void level3()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Swamp");
    }
}
