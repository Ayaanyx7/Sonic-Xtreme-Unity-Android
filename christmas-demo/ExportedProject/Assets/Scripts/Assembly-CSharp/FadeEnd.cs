using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeEnd : MonoBehaviour
{
	public bool gotoRAZfade;

	public GameObject check;

	private GrantAccessRAZ r;

	private void Start()
	{
		r = check.GetComponent<GrantAccessRAZ>();
	}

	private void Update()
	{
	}

	private void fadeEnd()
	{
		if (!r.gotoRAZ)
		{
			SceneManager.LoadScene("Menu");
		}
		else
		{
			SceneManager.LoadScene("Act1");
		}
	}
}
