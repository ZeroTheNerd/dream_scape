using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class PowerUps : MonoBehaviour

{
    private bool canInteract = false;
    protected Player player = null;
    [SerializeField] protected EnemyBehavior enemy = null;
    [SerializeField] protected GameObject powerUpSound = null;
    // Start is called before the first frame update


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && canInteract)
        {

            Interact();

            Destroy(gameObject);

        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
            player = other.GetComponent<Player>();
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
        }
    }

    virtual protected void Interact()
    {
        Debug.Log("Interacting...");
    }

   
}
