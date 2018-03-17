using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class BattleController : NetworkBehaviour {

	public GameObject waitingCanvas, powerUpSpawner;


	// Flags for battle
	// starting / ending
	[SyncVar]
	public bool battleStarted = false;
	[SyncVar]
	public bool battleEnded = false;

	// Flag for won/lost
	public bool won;

	// Reference to Network Manager
	CustomNetworkManager networkManager;

	void Start() {
		networkManager = GameObject.Find ("NetworkManager").GetComponent<CustomNetworkManager>();
	}

	void Update () {
		// Server loop
		// Mark the battle as started
		// Call RPC to enable player controlling
		if (isServer) {
			if (NetworkServer.connections.Count >= 2 && !battleStarted) {
				battleStarted = true;
				powerUpSpawner.SetActive (true);
			}
		}

		// Client loop
		// Disable waiting canvas when battle starts
		// and start sound/player controllers
		if (isClient) {
			if (battleStarted && waitingCanvas.activeSelf) {
				waitingCanvas.SetActive (false);
				GameObject.Find ("Aim").GetComponent<AimController> ().SetPlayer ();
				GameObject.Find ("Jukebox").GetComponent<AudioSource> ().Play ();
				networkManager.client.connection.playerControllers [0].gameObject.GetComponent<PlayerManager> ().enabled = true;
			}

			if (battleStarted && battleEnded) {
				GameObject localPlayer = networkManager.client.connection.playerControllers [0].gameObject;
				localPlayer.GetComponent<PlayerManager> ().enabled = false;
				if (localPlayer.GetComponent<CharController> ().HP > 0f) {
					won = true;
				} else {
					won = false;
				}
				StartCoroutine(EndBattle(won));
			}
		}
	}

	// End the battle
	// and directs players to
	// results scenes
	IEnumerator EndBattle(bool won) {
		// wait soldier death's animation
		yield return new WaitForSeconds (1.5f);
		if (isServer) {
			// wait players to be disconnected
			// server won/lost is handled
			// in the CustomNetworkManager script
		} else {
			networkManager.StopClient ();
			if (won) {
				SceneManager.LoadScene ("BattleWon");
			} else {
				SceneManager.LoadScene ("BattleLose");
			}
		}
	}
}
