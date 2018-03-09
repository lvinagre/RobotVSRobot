using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public abstract class BasePowerUp : NetworkBehaviour {

	// Power up time to live
	// (time it stays "alive
	// if no one gets it)
	protected float keepAlive = 10f;

	// Flag for standby powerup
	protected bool shouldDestroy = true;

	// Power Up sound
	[SerializeField] protected AudioClip powerUpSound;

	// Start the power routine
	// when hit
	// or destroy the old power up
	// if a new is overlaping it
	protected void OnTriggerEnter2D(Collider2D coll2d) {
		if (coll2d.gameObject.tag == "PowerUp") {
			if (coll2d.gameObject.GetComponent<BasePowerUp> ().keepAlive > gameObject.GetComponent<BasePowerUp> ().keepAlive) {
				DestroyPowerUp ();
			}
		} else {
			if (coll2d.gameObject.GetComponent<NetworkIdentity>() != null)
				if (coll2d.gameObject.GetComponent<NetworkIdentity>().isLocalPlayer)
					GetComponent<AudioSource> ().PlayOneShot (powerUpSound);
			gameObject.GetComponent<CircleCollider2D> ().enabled = false;
			StartCoroutine (OnContact (coll2d.gameObject));
		}
	}

	// Power up keep alive routine
	protected void Update () {
		keepAlive -= Time.deltaTime;

		if (shouldDestroy)
			if (keepAlive <= 0f)
				DestroyPowerUp();
	}

	// Disable power up object
	// (so it gets it only once)
	// to be used with timed power ups
	protected void DisablePowerUp() {
		shouldDestroy = false;
		gameObject.GetComponent<SpriteRenderer> ().enabled = false;
		gameObject.transform.GetChild(0).GetComponent<SpriteRenderer> ().enabled = false;
	}

	// Destroy power up
	protected void DestroyPowerUp() {
		GameObject.Destroy (gameObject);
	}

	// What to be done when hit
	// implemented on derived classes
	protected abstract IEnumerator OnContact (GameObject obj);
}
