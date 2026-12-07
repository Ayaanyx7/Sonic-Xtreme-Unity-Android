using UnityEngine;
using UnityEngine.SceneManagement;

public class XmasEndFadeOutToMenu : MonoBehaviour
{
	public XmasEndBtn btnScript;

	public void ActivateEnter()
	{
		btnScript.IsEnterReady = true;
	}

	public void ReturnToMenu()
	{
		SceneManager.LoadScene("ChristmasMenu");
	}
}
