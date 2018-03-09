using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class PowerUpSpawner : BaseSpawner {

	protected override IEnumerator Spawn() {
		yield return new WaitForSeconds (spawnInterval);
		GameObject powerUp = GameObject.Instantiate (SpawnPrefabList [Random.Range (0, SpawnPrefabList.Length)]) as GameObject;
		powerUp.transform.position = SpawnPoints [Random.Range (0, SpawnPoints.Length)].position;
		NetworkServer.Spawn (powerUp);
		StartCoroutine (Spawn ());
	}
}