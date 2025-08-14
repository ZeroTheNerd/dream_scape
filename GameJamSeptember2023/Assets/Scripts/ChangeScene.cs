using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private PlayerCamera player = null;
    public void SwitchScene(string sceneName)
    {
        if (player != null)
        {
            player.unlockMouse();
        }
        SceneManager.LoadScene(sceneName);
    }

    public void QuitTheGame()
    {
        Application.Quit();
    }
}
