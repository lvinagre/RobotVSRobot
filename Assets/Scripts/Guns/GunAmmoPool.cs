using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GunAmmoPool : NetworkBehaviour {

	// Ammo game object to pool
	[SerializeField] GameObject gunAmmo;

	// Ammo pool object
	[SerializeField] List<GameObject> gunAmmoPool;

	// Ammo pool starting size
	[SerializeField] int gunAmmoPoolSize;

	// Limit ammo pool growth
	[SerializeField] bool gunAmmoPoolLimited;


	// Set defaults
	void Reset () {
		gunAmmo = null;
		gunAmmoPoolSize = 10;
		gunAmmoPoolLimited = true;
	}

	// Create ammo pool and fill it
	void Start() {
		if (!isLocalPlayer)
			return;
		
		StartAmmoPool ();
	}

	// Create ammo pool and fill it
	public void StartAmmoPool() {
		gunAmmoPool = new List<GameObject> ();
		CmdFillAmmoPool ();
	}

	// Return a ammo game object
	// If allowed grows the pool
	// If none available, gets no ammo
	public GameObject getAmmo () {
		for (int i = 0; i < gunAmmoPool.Count; i++) {
			if (!gunAmmoPool [i].activeInHierarchy) {
				return gunAmmoPool [i];
			}
		}

		// If ammo pool is not limited in size
		// add a ammo to it
		if (!gunAmmoPoolLimited) {
			CmdCreateAmmo ();
			return getAmmo ();
		}

		return null;
	}
		
	void OnDestroy () {
		// Destroy all ammo
		// when the pool is destroyed
		for (int i = 0; i < gunAmmoPool.Count; i++) {
			Destroy (gunAmmoPool [i]);
		}
		gunAmmoPool = null;
	}

	// Fill ammo pool on server
	[Command]
	void CmdFillAmmoPool() {
		for (int i = 0; i < gunAmmoPoolSize; i++) {
			GameObject go = (GameObject)Instantiate (gunAmmo);
			gunAmmoPool.Add (go);
			go.SetActive (false);
		}
	}

	// Create simple ammo
	[Command]
	void CmdCreateAmmo() {
		GameObject go = Instantiate (gunAmmo);
		gunAmmoPool.Add (go);
		go.SetActive (false);
	}
}
