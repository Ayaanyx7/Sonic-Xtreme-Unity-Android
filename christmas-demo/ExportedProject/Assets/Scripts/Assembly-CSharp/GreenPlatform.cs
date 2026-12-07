using UnityEngine;

public class GreenPlatform : MonoBehaviour
{
	public Transform target;

	public float MoveSpeed = 2f;

	public float distToNode = 0.05f;

	public bool reverse;

	public bool activated;

	private Vector3 origin;

	private Vector3 curTarget;

	private bool first;

	private void Start()
	{
		origin = base.transform.position;
	}

	private void FixedUpdate()
	{
		if (reverse)
		{
			curTarget = origin;
		}
		else
		{
			curTarget = target.position;
		}
		if (activated)
		{
			if (Vector3.Distance(base.transform.position, curTarget) > distToNode)
			{
				base.transform.position += (curTarget - base.transform.position).normalized * MoveSpeed * Time.fixedDeltaTime;
			}
			else
			{
				activated = false;
			}
		}
	}

	public void activate()
	{
		if (!activated)
		{
			if (!first)
			{
				first = true;
			}
			else
			{
				reverse = !reverse;
			}
			activated = true;
		}
	}
}
