using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class RobotReplacementIndicator : MonoBehaviour {

	// Target object and Network Manager
	[SerializeField] GameObject target;
	[SerializeField] CustomNetworkManager networkManager;

	// Target direction
	Vector3 direction;

	// Angle to look at
	float angle;

	// Get reference to Network Manager
	void Start() {
		networkManager = GameObject.Find ("NetworkManager").GetComponent<CustomNetworkManager> ();
	}

	void Update () {

		// Find target
		if (target == null) {
			transform.GetChild (0).gameObject.SetActive (false);
			GetReplacementRobot ();
		}

		if (target != null) {
			if (target.GetComponent<CharController> ().isReplacement == false) {
				target = null;
			} else {
				if (!target.GetComponent<SpriteRenderer> ().isVisible && networkManager.client.connection.playerControllers [0].gameObject.tag == "Soldier") {
					transform.GetChild (0).gameObject.SetActive (true);
				} else {
					transform.GetChild (0).gameObject.SetActive (false);
				}

				direction = target.transform.position - networkManager.client.connection.playerControllers [0].gameObject.transform.position;
				angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
				transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
			}
		}
	}


	void GetReplacementRobot() {
		foreach (GameObject go in GameObject.FindGameObjectsWithTag("Robot")) {
			if (go.GetComponent<CharController> ().isReplacement == true) {
				target = go;
				break;
			}
		}
	}
}
