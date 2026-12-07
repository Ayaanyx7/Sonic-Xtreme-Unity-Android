using UnityEngine;

public class deleteplayerpref : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void deleteSave()
	{
		PlayerPrefs.DeleteAll();
	}
}
