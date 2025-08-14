using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HamburgerPowerUp : PowerUps
{
    // Start is called before the first frame update

    protected override void Interact()
    {
        enemy.RemoveHealth(1);
        player.BurgerPlayerHealth(10);
        Instantiate(powerUpSound);
        //base.Interact();
    }
}
