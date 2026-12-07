using System.Collections;
using UnityEngine;

public class DroppedRing : MonoBehaviour
{
	public GameObject child;

	private SphereCollider coll;

	public int enableRingTime;

	public int destroyRingTime;

	public bool destroy;

	private void Start()
	{
		if (enableRingTime == 0 || destroyRingTime == 0)
		{
			enableRingTime = 2;
			destroyRingTime = 6;
		}
		Physics.IgnoreLayerCollision(9, 9);
		Physics.IgnoreLayerCollision(9, 10);
		coll = child.GetComponent<SphereCollider>();
		coll.enabled = false;
		StartCoroutine(enableRing(2f));
		if (destroy)
		{
			StartCoroutine(destroyRing(6f));
		}
	}

	private void Update()
	{
	}

	private IEnumerator enableRing(float time)
	{
		yield return new WaitForSeconds(time);
		coll.enabled = true;
		child.transform.tag = "Ring";
	}

	private IEnumerator destroyRing(float time)
	{
		yield return new WaitForSeconds(time);
		Object.Destroy(base.transform.gameObject);
	}
}
