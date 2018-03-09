using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerAnimationController : NetworkBehaviour {

	// Get the player animator component
	[SerializeField] Animator animator;

	// Set default
	void Reset() {
		animator = GetComponent<Animator> ();
	}
		
	// Control walk animation when player moves
	public void Walk(float movement) {
		animator.SetFloat("pHorizontal", movement);
	}

	// Control fire animation when player fires
	public void Fire(bool isFiring) {
		animator.SetBool ("pFire", isFiring);
	}

	// Play death animation when player has no more health points
	public void Die() {
		animator.SetBool ("pHit", true);
	}
}
