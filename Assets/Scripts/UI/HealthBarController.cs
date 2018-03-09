using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour {

	CharController player;

	// Update player' health bar
	void Update () {
		if (player != null)
			gameObject.GetComponent<Slider> ().value = player.HP;
	}

	// Set health bar
	// to player's current char
	public void SetPlayerHpBar(CharController playerChar) {
		player = playerChar;
		gameObject.GetComponent<Slider> ().maxValue = player.MaxHP;
	}
}
