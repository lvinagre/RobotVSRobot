using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;

public class AimController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {

	// Local player manager reference
	public PlayerManager localPlayerManager;

	public void SetPlayer () {
		GetRobotPlayer ();
	}

	void Update(){
		if (localPlayerManager == null) {
			GetRobotPlayer ();

			if (localPlayerManager == null) {
				GetSoldierPlayer ();
			}
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		localPlayerManager.fireInput = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		localPlayerManager.fireInput = false;
	}

	void GetRobotPlayer() {
		foreach (GameObject go in GameObject.FindGameObjectsWithTag("Robot")) {
			if (go.GetComponent<NetworkIdentity> ().isLocalPlayer) {
				localPlayerManager = go.GetComponent<PlayerManager> ();
			}
		}
	}

	void GetSoldierPlayer() {
		foreach (GameObject go in GameObject.FindGameObjectsWithTag("Soldier")) {
			if (go.GetComponent<NetworkIdentity> ().isLocalPlayer) {
				localPlayerManager = go.GetComponent<PlayerManager> ();
			}
		}
	}
}
