using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityStandardAssets.CrossPlatformInput;

public class PlayerController : NetworkBehaviour {

	// Move the player
	public void Move(Vector2 movement, float speed) { 
		transform.Translate (movement.x * speed * Time.deltaTime, 0f, 0f);

	}

	// Make the player jump
	public void Jump(float jumpForce) {
		gameObject.GetComponent<Rigidbody2D> ().velocity = Vector2.zero;
		gameObject.GetComponent<Rigidbody2D> ().AddForce (Vector2.up * jumpForce);
	}
		
	// Turn the player
	[Command]
	public void CmdTurn(float sideAngle) {
		transform.rotation = Quaternion.Euler(0.0f, sideAngle, 0.0f);
		RpcTurn (sideAngle);
	}

	// Turn the player on client
	[ClientRpc]
	void RpcTurn(float sideAngle) {
		transform.rotation = Quaternion.Euler(0.0f, sideAngle, 0.0f);
	}
}
