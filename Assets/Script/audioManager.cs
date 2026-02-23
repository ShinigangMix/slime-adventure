using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class audioManager : MonoBehaviour
{
   [SerializeField] AudioSource musicSource;
   [SerializeField] AudioSource sfxSource;

    public AudioClip Title;
   public AudioClip Forest;
   public AudioClip Winter;
   public AudioClip Swamp;
   public AudioClip Victory;
   public AudioClip Coin;
   public AudioClip Damage;
   public AudioClip Death;
   public AudioClip Jump;
   public AudioClip Land;
   public static audioManager instance;
   private string currentScene = "";

   void Start()
    {
        PlaySceneMusic(); // Call this once when the game starts 
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name != currentScene)
        {
            PlaySceneMusic();
        }
    
    }
    public void PlayVictory()
    {
         musicSource.clip = Victory;
         musicSource.Play();
    }

    public void PlaySceneMusic()
    {
        currentScene = SceneManager.GetActiveScene().name;

        AudioClip newClip = null;

        switch (currentScene)
        {
            case "GreenForest":
                newClip = Forest;
                break;
            case "MushroomScene":
                newClip = Winter;
                break;
            case "Swamp":
                newClip = Swamp;
                break;
            case "Title":
                newClip = Title;
                break;
        }

        if (newClip != null && musicSource.clip != newClip)
        {
            musicSource.clip = newClip;
            musicSource.Play();
        }
    }


    private void Awake() {
        if(instance != null && instance != this){
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void playSFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}

