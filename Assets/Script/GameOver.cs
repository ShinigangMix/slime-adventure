using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameOver : MonoBehaviour
{
    [SerializeField] GameObject healthDisplayer;
    Canvas gameOver;
    public static GameOver instance;
    public fruitManager fm;
    audioManager audio;
    void Awake()
    {
         if (healthDisplayer== null)
        {
            healthDisplayer = Resources.FindObjectsOfTypeAll<GameObject>()
                        .FirstOrDefault(obj => obj.CompareTag("health"));
        }
        gameOver = GameObject.FindGameObjectWithTag("Over").GetComponent<Canvas>();
        fm = GameObject.FindGameObjectWithTag("sceneManager").GetComponent<fruitManager>();

        audio = GameObject.FindGameObjectWithTag("Audio").GetComponent<audioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartOver()
    {

        audio.PlaySceneMusic();
        if (persistData.Instance != null)
        {
            persistData.Instance.ResetPlayerHP();
        }

         gameOver.enabled = false;

        if (healthDisplayer != null)
        {
            healthDisplayer.SetActive(true);
        }
        fm.fruitCount = 0;
        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }


    public void Quit()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

}
