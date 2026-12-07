using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointPlatform : MonoBehaviour
{
	public Transform waypointParent;

	public List<Transform> wayPoints;

	public Transform curPoint;

	public int index;

	private bool reverse;

	public bool activated;

	private Vector3 dir;

	public float spd;

	public bool playerActivated;

	public bool playerToggle;

	public bool keepGoing;

	public bool loop;

	public float distToNode = 0.05f;

	private void Start()
	{
		if (distToNode == 0f)
		{
			distToNode = 0.05f;
		}
		wayPoints.AddRange(waypointParent.GetComponentsInChildren<Transform>());
		wayPoints.Remove(waypointParent);
	}

	private void Update()
	{
		if (activated)
		{
			movePlatform();
		}
	}

	private void movePlatform()
	{
		curPoint = wayPoints[index];
		dir = (curPoint.position - base.transform.position).normalized;
		if (!(Vector3.Distance(base.transform.position, curPoint.position) < distToNode))
		{
			return;
		}
		if (!reverse)
		{
			if (index < wayPoints.Count - 1)
			{
				index++;
				return;
			}
			if (loop && keepGoing)
			{
				index = 0;
				return;
			}
			reverse = true;
			index--;
			StartCoroutine(wait(2f));
			if (!keepGoing)
			{
				activated = false;
			}
		}
		else if (index > 0)
		{
			index--;
		}
		else
		{
			reverse = false;
			index++;
			if (!keepGoing)
			{
				activated = false;
			}
		}
	}

	private void FixedUpdate()
	{
		if (activated)
		{
			base.transform.position += dir * spd * Time.deltaTime;
		}
	}

	private IEnumerator wait(float sec)
	{
		yield return new WaitForSeconds(sec);
		activated = true;
	}
}
