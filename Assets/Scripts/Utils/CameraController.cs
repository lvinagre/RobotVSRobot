using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {

	// Player to follow
	public Transform player;

	// Store temp position
	// to modify Z
	Vector3 tempPosition;

	// Set camera position
	// matching player's position
	void LateUpdate() {
		if (player != null) {
			tempPosition = new Vector3 (player.position.x, player.position.y, transform.position.z);
			transform.position = tempPosition;
		}
	}
}
