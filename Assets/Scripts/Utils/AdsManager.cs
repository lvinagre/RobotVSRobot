using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Advertisements;

public class AdsManager : MonoBehaviour {

	#if UNITY_IOS
	private string gameId = "1729094";
	#elif UNITY_ANDROID
	private string gameId = "1729093";
	#endif

	string placementId = "video";

	[SerializeField] GameObject button;

	// Initialize game ads
	void Start ()
	{    
		if (Advertisement.isSupported)
			Advertisement.Initialize (gameId, true);
	}

	// Enable the button
	// if any
	void Update () {
		if (button)
			button.SetActive(Advertisement.IsReady(placementId));
	}

	// Show ads handling callback
	public void ShowAd ()
	{
		ShowOptions options = new ShowOptions();
		options.resultCallback = HandleAdsResult;

		Advertisement.Show(placementId, options);
	}

	// Callback method
	void HandleAdsResult (ShowResult result)
	{
		button.GetComponent<CanvasController> ().QuitGame ();
	}
}
