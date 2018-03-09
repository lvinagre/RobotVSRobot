using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GunController : NetworkBehaviour {

	// Ammo pool for the gun
	public GunAmmoPool gunAmmoPool;

	// Gun shooting interval (repeating fire)
	public float shootingInterval;

	// Gun force
	// (hp to decrease when hit by its ammo)
	[SyncVar]
	public float shootingForce;

	// Ammo speed
	float shootingSpeed = 10f;

	// Shooting sound
	[SerializeField] AudioClip gunShootingSound;

	// Player's gun game object
	// used to know where to shoot from
	Transform playerGun;

	void Awake () {
		playerGun = transform.GetChild (0);
	}

	void Reset () {
		gunAmmoPool = GetComponent<GunAmmoPool> ();
		shootingForce = 6f;
		shootingInterval = 1f;
	}

	// Fire when player's ask
	// getting ammo from pool
	// and adding velocity/damage
	[Command]
	public void CmdFire() {
		GameObject fire = gunAmmoPool.getAmmo ();
		if (fire) {
			fire.transform.position = playerGun.transform.position;
			fire.transform.rotation = playerGun.transform.rotation;
			fire.GetComponent<AmmoController> ().damage = shootingForce;
			fire.SetActive (true);
			fire.GetComponent<Rigidbody2D> ().velocity =  fire.transform.right * shootingSpeed;
			NetworkServer.Spawn (fire);
			RpcFireEffect ();
		}
	}

	[ClientRpc]
	public void RpcFireEffect() {
		if(gunShootingSound != null)
		 GetComponent<AudioSource> ().PlayOneShot (gunShootingSound);
	}
}
