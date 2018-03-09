using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPowerUp : BasePowerUp {

	// Power up timer
	// (time of effect)
	float powerUpTime = 10f;

	// Power up bonus
	float bonusPercentage = .5f;

	// What to be done when hit
	protected override IEnumerator OnContact (GameObject obj)
	{
		if (!isServer)
			yield return null;
		
		// If hit by Robot/Soldier
		// disable the power up object
		// set the bonus for desired time
		// and destroy the power up after
		if (obj.tag == "Robot" || obj.tag == "Soldier") {
			DisablePowerUp ();
			obj.GetComponent<GunController> ().shootingForce *= (1 + bonusPercentage);
			yield return new WaitForSeconds (powerUpTime);
			if (obj != null)
				obj.GetComponent<GunController> ().shootingForce /= (1 + bonusPercentage);
			DestroyPowerUp();
		// if hit by ammo
		// the power up is destroyed
		}
	}
}
