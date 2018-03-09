using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifePowerUp : BasePowerUp {

	// Power up bonus
	float bonusPoints = 250f;

	// What to be done when hit
	protected override IEnumerator OnContact (GameObject obj)
	{
		if (!isServer)
			yield return null;
		
		// If hit by Robot/Soldier
		// give HP bonus
		// and destroy the power up after
		if (obj.tag == "Robot" || obj.tag == "Soldier") {
			// Only recover HP if robot
			// but soldier is able to destroy it
			// to prevent the oponent from getting it
			if (obj.tag == "Robot") {
				CharController objChar = obj.GetComponent<CharController> ();
				if (objChar.HP + bonusPoints >= objChar.MaxHP) {
					objChar.HP = objChar.MaxHP;
				} else {
					objChar.HP += bonusPoints;
				}
			}
			DisablePowerUp ();
			yield return new WaitForSeconds(powerUpSound.length);
			DestroyPowerUp ();
		// if hit by ammo
		// the power up is destroyed
		}
	}
}
