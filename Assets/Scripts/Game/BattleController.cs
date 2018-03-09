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
		if (isClient) {
			if (battleStarted && waitingCanvas.activeSelf) {
				waitingCanvas.SetActive (false);
				GameObject.Find ("Jukebox").GetComponent<AudioSource> ().Play ();
				networkManager.client.connection.playerControllers [0].gameObject.GetComponent<PlayerManager> ().enabled = true;
			}

			if (battleStarted && battleEnded && networkManager.IsClientConnected()) {
				GameObject localPlayer = networkManager.client.connection.playerControllers [0].gameObject;
				localPlayer.GetComponent<PlayerManager> ().enabled = false;
				if (localPlayer.GetComponent<CharController> ().HP > 0f) {
					StartCoroutine(EndBattle(true));
				} else {
					StartCoroutine(EndBattle(false));
				}
			}
		}
	}

	// End the battle
	// and directs players to
	// results scenes
	IEnumerator EndBattle(bool won) {
		yield return new WaitForSeconds (1.5f);
		if (isServer) {
			networkManager.StopHost ();
			if (won) {
				SceneManager.LoadScene ("BattleWon");
			} else {
				SceneManager.LoadScene ("BattleLose");
			}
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
