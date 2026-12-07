using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MPlatformPingPong : MonoBehaviour
{
	public Transform wayPointParent;

	public int index;

	public List<Transform> points;

	private Vector3 dir;

	public float spd;

	public float waitSpd;

	public bool doesWait;

	private bool wait;

	public bool offsetStart;

	public float offsetStartTime;

	public float distFromNodeChange = 0.05f;

	private void Start()
	{
		if (!doesWait)
		{
			wait = false;
		}
		if (offsetStart)
		{
			wait = true;
			StartCoroutine(toggleWait(offsetStartTime));
		}
		points.AddRange(wayPointParent.GetComponentsInChildren<Transform>());
		points.Remove(wayPointParent);
	}

	private void Update()
	{
		Transform transform = points[index];
		dir = (transform.position - base.transform.position).normalized;
		if (Vector3.Distance(base.transform.position, transform.position) < distFromNodeChange)
		{
			if (index == 1)
			{
				index = 0;
			}
			else
			{
				index = 1;
			}
			if (doesWait)
			{
				wait = true;
				StartCoroutine(toggleWait(waitSpd));
			}
		}
	}

	private void FixedUpdate()
	{
		if (!wait)
		{
			base.transform.position += dir * spd * 60f * Time.deltaTime;
		}
	}

	private IEnumerator toggleWait(float spd)
	{
		yield return new WaitForSeconds(spd);
		wait = false;
	}
}
