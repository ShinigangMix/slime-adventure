using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class pauseManager : MonoBehaviour
{
    GameObject PauseMenu;
    Canvas pauseCanvas;
    GameObject Finish;
    public static pauseManager instance;
    void Start()
    {

         pauseCanvas = GameObject.FindGameObjectWithTag("Pause").GetComponent<Canvas>();


         Finish = Resources.FindObjectsOfTypeAll<GameObject>()
                        .FirstOrDefault(obj => obj.CompareTag("Finish"));
                        
         

    }

    private void Awake() {
        if(instance != null && instance != this){
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Resume()
    {
        pauseCanvas.enabled = false;
        Time.timeScale = 1;
    }

    public void Quit()
    {
     pauseCanvas.enabled = false;  
    UnityEngine.SceneManagement.SceneManager.LoadScene("Title");
    }

}
