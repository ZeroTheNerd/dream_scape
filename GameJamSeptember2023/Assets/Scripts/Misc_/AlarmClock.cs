using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlarmClock : MonoBehaviour
{
    private bool canExit = false;
    [SerializeField] Player player = null;
    [SerializeField] List<GameObject> realWorld = new List<GameObject>();
    [SerializeField] List<GameObject> dreamWorld = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canExit)
        {
            ChengeWorld();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canExit = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canExit = false;
        }
    }

    public void ChengeWorld()
    {
        player.setIfInDreamWorld(false);
        for(int i = 0; i < dreamWorld.Count; i++)
        {
            dreamWorld[i].SetActive(false);
        }

        for (int i = 0; i < realWorld.Count; i++)
        {
            realWorld[i].SetActive(true);
        }
    }
}
