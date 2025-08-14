using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeedPowerUp : PowerUps
{
    protected override void Interact()
    {
        player.updateSpeed(3f);
        Instantiate(powerUpSound);

        //base.Interact();
    }
}
