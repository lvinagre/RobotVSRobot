using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public abstract class BaseSpawner : NetworkBehaviour {

	// List of spawnable objects
	[SerializeField] protected GameObject[] SpawnPrefabList;

	// List of places to spawn objects
	[SerializeField] protected Transform[] SpawnPoints;

	// Spawn interval
	[SerializeField] protected float spawnInterval;

	// Start the spawn routine
	void Start() {
		StartCoroutine (Spawn ());
	}

	// How to spawn the objects
	protected abstract IEnumerator Spawn ();
}
