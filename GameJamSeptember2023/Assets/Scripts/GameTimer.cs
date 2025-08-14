using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
//using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text = null;
    [SerializeField] private int timeSeconds = 120;
    [SerializeField] private ChangeScene changeScene = null;
    [SerializeField] private PlayerCamera player = null;
    // Start is called before the first frame update
    void Start()
    {
        text.text = "Time Left:" + timeSeconds;
        StartCoroutine(TheTimer());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator TheTimer()
    {
        yield return new WaitForSeconds(1);
        timeSeconds--;
        text.text = "Time Left:" + timeSeconds;
        if(timeSeconds <= 0)
        {
            player.unlockMouse();
            changeScene.SwitchScene("GameOver");
        }
        StartCoroutine(TheTimer());
    }
}
