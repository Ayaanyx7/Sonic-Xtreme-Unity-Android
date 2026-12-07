using System.Collections;
using UnityEngine;

public class FadeOutRAZ : MonoBehaviour
{
	public GameObject fadeToBlack;

	public bool collided;

	private void Start()
	{
		collided = false;
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !collided)
		{
			StartCoroutine(fadeOut());
			collided = true;
		}
	}

	private IEnumerator fadeOut()
	{
		yield return new WaitForSeconds(6f);
		fadeToBlack.SetActive(value: true);
	}
}
