using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class sceneLoader : MonoBehaviour
{

    public static sceneLoader instance;
    [SerializeField] GameObject PauseMenu;
    Canvas pauseCanvas;

    // Start is called before the first frame update
    void Start()
    {

       pauseCanvas = GameObject.FindGameObjectWithTag("Pause").GetComponent<Canvas>();

        
    }

    void Awake()
    {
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
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MushroomScene");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("GreenForest");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Swamp");
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseCanvas.enabled = true;
            Time.timeScale = 0;
        }
    }
}
