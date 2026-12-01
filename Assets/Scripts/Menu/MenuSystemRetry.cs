using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSystemRetry : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene("Nivel");
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
