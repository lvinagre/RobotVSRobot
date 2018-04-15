using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class RobotSpawner : BaseSpawner {

	// RobotSpawner not using interval spawn
	protected override IEnumerator Spawn() {
		yield return null;
	}

	// Spawn a Robot at random location
	public void SpawnRandomRobot() {
		GameObject go = Instantiate (SpawnPrefabList[0]);
		Transform randomPos = SpawnPoints [Random.Range (0, SpawnPoints.Length)].transform;
		go.transform.position = randomPos.position;
		go.transform.rotation = randomPos.rotation;
		go.GetComponent<CharController> ().isReplacement = true;
		NetworkServer.Spawn (go);
	}
}
