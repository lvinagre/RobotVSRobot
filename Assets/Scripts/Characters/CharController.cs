using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class CharController : NetworkBehaviour {

	[SerializeField] GameObject soldier;


	// Char health points
	[SyncVar]
	public float HP = 0.0f;
	public float MaxHP = 0.0f;

	// Death flag
	[SyncVar]
	bool isDead = false;

	// Char walking speed
	public float walkingSpeed = 0.0f, jumpForce = 0.0f;

	// Char death sound
	[SerializeField] AudioClip charDeathSound;

	void Update() {
		if (!isLocalPlayer)
			return;

		// End the game as a player's health reach 0
		if (HP <= 0 && !isDead)
			CmdOnKill ();
	}

	void OnCollisionEnter2D (Collision2D collision) {
		// Check if robot is hitting a soldier
		// which shoud die on contact
		if (tag == "Robot") {
			if (collision.collider.tag == "Soldier")
				collision.collider.GetComponent<CharController> ().HP = 0;
		}
	}


	[Command]
	public void CmdOnKill(){
		isDead = true;
		// Check if
		// a soldier should be spawned (robot's death)
		// or the game shall end (soldier's death)
		if (tag == "Robot") {
			GameObject go = Instantiate (soldier);
			go.transform.position = transform.position;
			go.transform.rotation = transform.rotation;
			Destroy (gameObject);
			NetworkServer.Spawn (go);
			NetworkServer.ReplacePlayerForConnection(GetComponent<NetworkIdentity>().connectionToClient, go, GetComponent<NetworkIdentity>().playerControllerId);
		} else if (tag == "Soldier") {
			RpcDeathSound ();
			GetComponent<PlayerManager> ().PlayerDeath ();
			RpcOnKill ();
		}
	}

	// End the game on the clients
	[ClientRpc]
	void RpcOnKill() {
		GetComponent<PlayerManager> ().PlayerDeath ();
	}

	[ClientRpc]
	void RpcDeathSound() {
		GetComponent<AudioSource> ().PlayOneShot (charDeathSound);
	}
}
