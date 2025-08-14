using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestRandomizer : MonoBehaviour
{   [SerializeField] private List<Chest> chestList = new List<Chest>();
    [SerializeField] private HamburgerPowerUp hamburgerPowerUp = null;
    [SerializeField] private AttackPowerUp attackPowerUp = null;
    [SerializeField] private SeedPowerUp SeedPowerUp = null;

    // Start is called before the first frame update
    void Start()
    {

        for (int i = 0; i <= chestList.Count - 1; i++)
        {
            int rndNum = Random.Range(1, 4);
            if (rndNum == 1)
            {
                chestList[i].setItem(attackPowerUp);
            }
            else if (rndNum == 2)
            {
                chestList[i].setItem(SeedPowerUp);
            }
            else if (rndNum == 3)
            {
                chestList[i].setItem(null);
            }
        }
        int burgerNumber= Random.Range(0, chestList.Count - 1);
        chestList[burgerNumber].setItem(hamburgerPowerUp);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
