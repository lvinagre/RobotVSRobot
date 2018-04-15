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

	// Replacement flag
	[SyncVar]
	public bool isReplacement = false;

	// Char walking speed
	public float walkingSpeed = 0.0f, jumpForce = 0.0f;

	// Char death sound
	[SerializeField] AudioClip charDeathSound;

	void Update() {
		// Destroy replacement robot if health reach 0
		if (isServer) {
			if (HP <= 0 && isReplacement)
				Destroy (gameObject);
		}

		if (!isLocalPlayer)
			return;

		// End the game as a player's health reach 0
		if (HP <= 0 && !isDead && !isReplacement)
			CmdOnKill ();
	}

	void OnCollisionEnter2D (Collision2D collision) {
		if (isServer) {
			// Check if robot is hitting a soldier
			// which shoud die on contact
			if (tag == "Robot") {
				if (collision.collider.tag == "Soldier") {
					// Check if it's the enemy robot
					if (connectionToClient != null) {
						collision.collider.GetComponent<CharController> ().HP = 0;
					} else {
						isReplacement = false;
						NetworkServer.ReplacePlayerForConnection (collision.gameObject.GetComponent<NetworkIdentity> ().connectionToClient, gameObject, collision.gameObject.GetComponent<NetworkIdentity> ().playerControllerId);
						Destroy (collision.gameObject);
						gameObject.GetComponent<GunAmmoPool> ().StartAmmoPool ();
						RpcEnableChar (gameObject);
					}
				}
			}
		}
	}


	[Command]
	public void CmdOnKill(){
		isDead = true;

		// Check if
		// a soldier should be spawned with a random replacement (robot's death)
		// or the game shall end (soldier's death)
		if (tag == "Robot") {
			SpawnSoldier4Robot (gameObject);
			GameObject.Find ("RobotSpawner").GetComponent<RobotSpawner> ().SpawnRandomRobot ();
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

	[ClientRpc]
	void RpcEnableChar(GameObject character) {
		character.GetComponent<PlayerManager> ().enabled = true;
	}

	void SpawnSoldier4Robot(GameObject robot) {
		GameObject go = Instantiate (soldier);
		go.transform.position = robot.transform.position;
		go.transform.rotation = robot.transform.rotation;
		Destroy (robot);
		NetworkServer.Spawn (go);
		NetworkServer.ReplacePlayerForConnection(robot.GetComponent<NetworkIdentity>().connectionToClient, go, robot.GetComponent<NetworkIdentity>().playerControllerId);
	}
}
