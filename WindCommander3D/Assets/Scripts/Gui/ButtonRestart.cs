using UnityEngine;
using System.Collections;

public class ButtonRestart : MonoBehaviour {

	void OnClick()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
	}
}
