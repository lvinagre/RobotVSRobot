using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpController : MonoBehaviour {

	// Control floor contact for jumping
	void OnCollisionEnter2D(Collision2D collision) {
		if (collision.gameObject.tag == "Floor")
			transform.parent.GetComponent<PlayerManager>().isJumping = false;
	}

	void OnCollisionExit2D(Collision2D collision) {
		if (collision.gameObject.tag == "Floor")
			transform.parent.GetComponent<PlayerManager>().isJumping = true;
	}
}
