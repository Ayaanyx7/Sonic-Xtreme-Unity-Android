using UnityEngine;

public class HatCollect : MonoBehaviour
{
	private GameObject player;

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player");
		base.transform.tag = "Untagged";
	}

	private void Update()
	{
	}
}
