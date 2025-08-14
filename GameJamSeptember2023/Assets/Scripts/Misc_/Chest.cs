using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Chest : MonoBehaviour
{
    [SerializeField] private float openTimer = 10.0f;
    [SerializeField] private PowerUps item = null;
    [SerializeField] private Player player = null;
    private bool canOpen = false;
    private bool hasOpened = false;
    //private bool isOpening = false;
    private float currentTimer = 0.0f;
    [SerializeField]private GameObject openBoxModel = null;
    [SerializeField]private GameObject closeBoxModel = null;
    [SerializeField] private Transform itemSpawnPoint = null;
    // Start is called before the first frame update
    void Start()
    {
        //boxCollider = this.gameObject.GetComponent<BoxCollider>();
        openBoxModel.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canOpen && player.getCanInteract() && !hasOpened)
        {
            StartOpeningChest();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            player = other.gameObject.GetComponent<Player>();
            canOpen = true;
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canOpen = false;    
        }
    }

    private void StartOpeningChest()
    {
        player.setCanInteract(false);
        StartCoroutine(OpenChestWithTimer());
    }

    private void OpenChest()
    {
        if (item != null)
        {
            Instantiate(item, itemSpawnPoint.position, Quaternion.identity);
        }
       
        closeBoxModel.SetActive(false);
        openBoxModel.SetActive(true);
        

        currentTimer = 0.0f;
        canOpen = false;
        //isOpening = false;
        hasOpened = true;

        Debug.Log("Chest Opened!");
    }
 

    private IEnumerator OpenChestWithTimer()
    {
    //isOpening = true;
    while(currentTimer < openTimer)
    {
        openBoxModel.SetActive(false);
        closeBoxModel.SetActive(true);
        currentTimer += Time.deltaTime;
        Debug.Log("Opening chest. Time: " + currentTimer);
        yield return null;
    }
        
        OpenChest();
        player.setCanInteract(true);
    }

    public void setItem(PowerUps item)
    {
        this.item = item;
    }

    

}

