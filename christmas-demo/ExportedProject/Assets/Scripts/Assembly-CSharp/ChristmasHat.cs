using System.Collections;
using UnityEngine;

public class ChristmasHat : MonoBehaviour
{
	private Transform player;

	public ChristmasLevelManager manage;

	private bool collected;

	private void Start()
	{
	}

	private void Update()
	{
		if (collected)
		{
			base.transform.RotateAround(player.transform.position, Vector3.right, 250f * Random.Range(1f, 2f) * Time.deltaTime);
			base.transform.RotateAround(player.transform.position, Vector3.up, 250f * Random.Range(1f, 2f) * Time.deltaTime);
			Vector3 vector = player.transform.position - base.transform.position;
			base.transform.position += vector * 30f * Time.deltaTime;
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.zero, 6f * Time.deltaTime);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !collected)
		{
			player = other.transform;
			Debug.Log("Got hat!");
			collect();
		}
	}

	private void collect()
	{
		collected = true;
		StartCoroutine(destroy(3f));
	}

	private IEnumerator destroy(float sec)
	{
		yield return new WaitForSeconds(sec);
		Object.Destroy(base.gameObject);
	}
}
