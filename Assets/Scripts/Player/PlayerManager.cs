using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityStandardAssets.CrossPlatformInput;

public class PlayerManager : NetworkBehaviour {

	// Contant for side angles (used to turn player)
	const float left = 180f, right = 0f;

	// Controling inputs
	[SerializeField] string controlAxis, jumpAxis;
	public bool fireInput;

	// Store input movement
	Vector2 tempMove;

	// Player controller component
	[SerializeField] PlayerController playerController;
	[SerializeField] GunController gunController;

	// Player animator controller component
	[SerializeField] PlayerAnimationController playerAnimationController;

	// Player flags and firing timer
	bool isFiring = false;
	public bool isJumping = false;
	float firingTimer;

	// Current character controller
	[SerializeField] CharController charController;

	// Set player control's default values
	void Reset() {
		controlAxis = "Horizontal";
		jumpAxis = "Vertical";
		fireInput = false;
		playerController = GetComponent<PlayerController> ();
		gunController = GetComponent<GunController> ();
		playerAnimationController = GetComponent<PlayerAnimationController> ();
		charController = GetComponent<CharController> ();
		isFiring = false;
		firingTimer = gunController.shootingInterval;
	}

	void Update () {
		if (!isLocalPlayer)
			return;
		
		// Store temporary movement value
		float xValue = CrossPlatformInputManager.GetAxisRaw (controlAxis);
		float yValue = CrossPlatformInputManager.GetAxisRaw (jumpAxis);
		tempMove = new Vector2 (Mathf.Abs (xValue), yValue);

		// Check for Fire
		if (fireInput) {
			if (firingTimer >= gunController.shootingInterval) {
				isFiring = true;
				playerAnimationController.Fire (isFiring);
				gunController.CmdFire ();
				firingTimer = 0.0f;
			} else {
				firingTimer += Time.deltaTime;
			}
		} else {
			isFiring = false;
			playerAnimationController.Fire (isFiring);
		}
			
		// Move the player (if not firing)
		if (!isFiring) {
			playerController.Move (tempMove, charController.walkingSpeed);
			playerAnimationController.Walk (Mathf.Abs (xValue));
		}

		// Face the player correctly
		if (xValue < 0f) {
			playerController.CmdTurn (left);
		} else if (xValue > 0f) {
			playerController.CmdTurn (right);
		}
	}

	// Jump update
	void FixedUpdate() {
		if (tempMove.y >= 0.5f && !isJumping && !isFiring)
			playerController.Jump (charController.jumpForce);
	}

	// Animate and disable manager
	// on player's death
	public void PlayerDeath() {
		playerAnimationController.Die ();
		GameObject.Find ("BattleController").GetComponent<BattleController> ().battleEnded = true;
	}

	// Link HPBar with player's health
	public override void OnStartLocalPlayer()
	{
		if (GameObject.Find ("HPBar") != null)
			GameObject.Find ("HPBar").GetComponent<HealthBarController> ().SetPlayerHpBar (GetComponent<CharController> ());
		Camera.main.gameObject.GetComponent<CameraController> ().player = gameObject.transform;
	}
}