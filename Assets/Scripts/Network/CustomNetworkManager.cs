using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class CustomNetworkManager : NetworkManager {

	// Array of Battle scenes
	[SerializeField] string[] battleScenesNames;

	// Drop the battle and stop server
	// if any player drops
	public override void OnServerDisconnect (NetworkConnection conn)
	{
		bool hasStarted = GameObject.Find ("BattleController").GetComponent<BattleController> ().battleStarted;
		bool hasEnded = GameObject.Find ("BattleController").GetComponent<BattleController> ().battleEnded;
		bool won = GameObject.Find ("BattleController").GetComponent<BattleController> ().won;
		base.OnServerDisconnect (conn);
		StopHost ();
		if (hasStarted && !hasEnded)
			SceneManager.LoadScene ("BattleDropped");


		// Handle server on EndBattle
		if (hasStarted && hasEnded) {
			if (won) {
				SceneManager.LoadScene ("BattleWon");
			} else {
				SceneManager.LoadScene ("BattleLose");
			}
		}
	}

	// Show error if clients fail to connect
	// or drops battle if it has already started and
	// a player drops off it.
	public override void OnClientDisconnect (NetworkConnection conn)
	{
		if (SceneManager.GetActiveScene ().name == "Menu") {
			GameObject.Find ("JoinGame").GetComponent<CanvasController> ().FailedToConnect ();
		} else {
			bool hasStarted = GameObject.Find ("BattleController").GetComponent<BattleController> ().battleStarted;
			bool hasEnded = GameObject.Find ("BattleController").GetComponent<BattleController> ().battleEnded;
			base.OnClientDisconnect (conn);
			StopClient ();
			if (hasStarted && !hasEnded)
				SceneManager.LoadScene ("BattleDropped");
		}
	}

	// Show error if clients fail to connect
	public override void OnClientError(NetworkConnection conn, int errorCode) {
		if (SceneManager.GetActiveScene ().name == "Menu" && errorCode == 11) {
			GameObject.Find ("JoinGame").GetComponent<CanvasController> ().FailedToConnect ();
		} else {
			base.OnClientError (conn, errorCode);
		}
	}

	// Set host's battle scene on connecting clients
	public override void OnClientConnect(NetworkConnection conn) {
		onlineScene = NetworkManager.networkSceneName;
		base.OnServerConnect (conn);
	}

	// Randomize playing level
	public string SetRandomScene() {
		return battleScenesNames[Random.Range(0, battleScenesNames.Length)];
	}
}
