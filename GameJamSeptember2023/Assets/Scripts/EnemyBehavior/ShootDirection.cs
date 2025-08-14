using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootDirection : MonoBehaviour
{
    [SerializeField] private GameObject player = null;
    // Update is called once per frame
    void Update()
    {
        if(player == null)
        {
            player = GameObject.Find("Player");
        }
        Vector3 lookPoint = new Vector3(player.transform.position.x, player.transform.position.y, 0);
        transform.LookAt(player.GetComponent<Player>().getTargetPoint());
    }
}
