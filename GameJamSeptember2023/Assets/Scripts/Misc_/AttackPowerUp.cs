using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPowerUp : PowerUps
{
    protected override void Interact()
    {
        player.updateDmg(1);
        Instantiate(powerUpSound);

        //base.Interact();
    }
}
