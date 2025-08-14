using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinGame : MonoBehaviour
{
    [SerializeField] private Transform badGuyParent = null;
    [SerializeField] private ChangeScene changeScene = null;
    [SerializeField] private PlayerCamera player = null;

    // Update is called once per frame
    void Update()
    {
        if(badGuyParent.childCount <= 0)
        {
            player.unlockMouse();
            changeScene.SwitchScene("Victory");
        }
    }
}
