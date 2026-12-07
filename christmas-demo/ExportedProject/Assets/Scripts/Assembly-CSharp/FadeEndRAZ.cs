using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeEndRAZ : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void fadeEnd()
	{
		SceneManager.LoadScene("Act2");
	}
}
