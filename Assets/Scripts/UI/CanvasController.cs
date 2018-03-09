using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasController : MonoBehaviour {

	// Game's network manager
	public CustomNetworkManager networkManager;

	// host address (when joining a game)
	public Text hostAddress;

	// host IP (when hosting)
	public Text hostIp;

	// flag to check if player
	// is in joining canvas
	public static bool isJoining = false;

	// Sprites to control
	// the "join" button state
	public Sprite active, disabled;

	// Game object to show error
	// when failing to connect
	public GameObject connectionErrorText;

	// Transition from actual canvas to the specified
	public void SwapCanvas (GameObject canvas2Enable) {
		gameObject.transform.parent.gameObject.SetActive (false);
		canvas2Enable.SetActive (true);
	}

	// Start the game as host and client
	public void HostGame () {
		networkManager.onlineScene = networkManager.SetRandomScene ();
		networkManager.StartHost(null, 1);
	}

	// Joins a game on specified host
	public void JoinGame () {
		networkManager.networkAddress = hostAddress.text;
		networkManager.StartClient ();
	}

	// Quit the game when opponent dropped
	public void QuitGame() {
		SceneManager.LoadScene ("Menu");
	}

	// Stop the host (cancel game
	// while waiting for opponent
	public void CancelGame() {
		networkManager.StopHost ();
		SceneManager.LoadScene ("Menu");
	}

	public void SetJoining (bool value) {
		isJoining = value;
	}

	void Update() {
		// Control join game button state
		// while host address has (not) been filled
		if (gameObject.name == "JoinGame") {
			if (isJoining && hostAddress.text != "") {
				gameObject.GetComponent<Image> ().sprite = active;
				gameObject.transform.GetChild (0).GetComponent<Text> ().color = new Color (1f, 1f, 1f, 1f);
				gameObject.GetComponent<Button> ().interactable = true;
			} else {
				gameObject.GetComponent<Image> ().sprite = disabled;
				gameObject.transform.GetChild (0).GetComponent<Text> ().color = new Color (1f, 1f, 1f, 0.384f);
				gameObject.GetComponent<Button> ().interactable = false;
			}
		}
	}

	// Reset Network Manager if missing on start
	void Start() {
		if (GameObject.Find ("NetworkManager") != null)
			networkManager = GameObject.Find ("NetworkManager").GetComponent<CustomNetworkManager>();

		// Show host IP while waiting opponent
		if (hostIp != null) {
			if (networkManager.client.serverIp == "") {
				hostIp.text = "HOST IP IS     " + Network.player.ipAddress;
			} else {
				hostIp.text = "HOST IP IS     " + networkManager.client.serverIp;
			}
		}
	}

	// Show an error mark
	// if failed to connect to host
	public void FailedToConnect() {
		connectionErrorText.SetActive (true);
		GameObject.Find ("CanvasLoad").SetActive (false);
	}
}
