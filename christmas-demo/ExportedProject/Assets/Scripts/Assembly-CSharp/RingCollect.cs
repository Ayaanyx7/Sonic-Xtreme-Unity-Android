using UnityEngine;

public class RingCollect : MonoBehaviour
{
	private GameObject player;

	private float addedSpd;

	private bool dropped;

	private void Start()
	{
		player = GameObject.FindGameObjectWithTag("Player");
		base.transform.tag = "Untagged";
	}

	private void Update()
	{
		base.transform.RotateAround(player.transform.position, Vector3.right, 250f * Random.Range(1f, 2f) * Time.deltaTime);
		base.transform.RotateAround(player.transform.position, Vector3.up, 250f * Random.Range(1f, 2f) * Time.deltaTime);
		if (addedSpd < 50f)
		{
			addedSpd += 13f * Time.deltaTime;
		}
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.zero, 2.3999999f * Time.deltaTime);
		if (base.transform.localScale == Vector3.zero)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void FixedUpdate()
	{
		Vector3 vector = player.transform.position - base.transform.position;
		base.transform.position += vector * 1.78f * addedSpd * Time.deltaTime;
	}
}
