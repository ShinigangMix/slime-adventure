using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class victoryScreen : MonoBehaviour
{
    GameObject Finish;
    public void playAgain()
    {
        Finish.SetActive(false);
         UnityEngine.SceneManagement.SceneManager.LoadScene("MushroomScene");
    }
}
