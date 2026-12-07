using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFadeOutNextLvl : MonoBehaviour
{
	public void LoadXmasLvl()
	{
		SceneManager.LoadScene("ChristmasLevel");
	}
}
