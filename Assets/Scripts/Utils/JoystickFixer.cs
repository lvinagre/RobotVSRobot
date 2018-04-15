using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class JoystickFixer : MonoBehaviour {

	// Fix joystick movement range according to screen size
	void Start () {
		GetComponent<Joystick> ().MovementRange = Screen.currentResolution.height * 50 / 1080;
	}
}
