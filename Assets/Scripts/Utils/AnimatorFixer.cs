using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorFixer : MonoBehaviour {

	// Time to delay
	[SerializeField] float delayTime = 0f;

	// Fix position
	[SerializeField] bool fixX = false, fixY = false;
	Vector3 defaultPosition, tempPosition;

	// Enable renderer
	[SerializeField] bool enableRenderer = false;

	// Delays the activation
	// of the game object animator
	IEnumerator Start () {
		defaultPosition = transform.position;
		yield return new WaitForSeconds (delayTime);
		if (enableRenderer)
			GetComponent<SpriteRenderer> ().enabled = true;
		GetComponent<Animator> ().enabled = true;
	}

	void LateUpdate() {
		// Resets fixed position
		if (fixX) {
			tempPosition = new Vector3(defaultPosition.x, transform.position.y, transform.position.z);
			transform.position = tempPosition;
		}

		if (fixY) {
			tempPosition = new Vector3(transform.position.x, defaultPosition.y, transform.position.z);
			transform.position = tempPosition;
		}
	}
}
