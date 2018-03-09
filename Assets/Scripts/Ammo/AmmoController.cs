using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class AmmoController : NetworkBehaviour {

	// Damage to apply on hit
	public float damage = 0.0f;

	// Particle Systems
	[SerializeField] GameObject normalEffect, disableEffect;

	// Ammo impact sound
	[SerializeField] AudioClip ammoImpactSound;

	// flag for effects
	[SerializeField] bool disableWithEffects = false;

	void OnCollisionEnter2D(Collision2D collision) {
		if (isServer)
			// Deal damage if hitting a player
			if (collision.collider.tag == "Robot" || collision.collider.tag == "Soldier")
				// Decrease the hit player health
				collision.collider.GetComponent<CharController> ().HP -= damage;

		StartCoroutine (ReturnToPool (disableWithEffects));
	}

	void OnTriggerEnter2D(Collider2D collider) {
		if (collider.tag == "PowerUp") {
			if (isServer)
				// Destroy power up if hitting one
				GameObject.Destroy (collider.gameObject);

			StartCoroutine (ReturnToPool (disableWithEffects));
		}
	}

	void OnParticleCollision(GameObject obj) {
		StartCoroutine (ReturnToPool (disableWithEffects));
	}

	// Return the ammo to the pool
	IEnumerator ReturnToPool(bool withEffect) {
		if (withEffect) {
			GetComponent<Renderer> ().enabled = false;
			GetComponent<BoxCollider2D>().enabled = false;
			GetComponent<Rigidbody2D> ().velocity = Vector2.zero;
			normalEffect.SetActive (false);
			if (ammoImpactSound != null)
				GetComponent<AudioSource> ().PlayOneShot (ammoImpactSound);
			disableEffect.SetActive (true);
			yield return new WaitForSeconds (disableEffect.GetComponent<ParticleSystem> ().main.duration);
			GetComponent<Renderer> ().enabled = true;
			GetComponent<BoxCollider2D>().enabled = true;
			disableEffect.SetActive (false);
			normalEffect.SetActive (true);
			if (isServer) {
				gameObject.SetActive (false);
				NetworkServer.UnSpawn (gameObject);
			}
		} else {
			if (isServer) {
				gameObject.SetActive (false);
				NetworkServer.UnSpawn (gameObject);
			}
			yield return null;
		}
	}
}