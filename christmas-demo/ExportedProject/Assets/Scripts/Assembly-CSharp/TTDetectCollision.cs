using UnityEngine;

public class TTDetectCollision : MonoBehaviour
{
	private TeaterTotPlatform plat;

	public float sphereRadius;

	public float dist;

	private bool toggle;

	private void Start()
	{
		plat = base.transform.parent.GetComponent<TeaterTotPlatform>();
	}

	private void Update()
	{
		if (Physics.SphereCast(base.transform.position, sphereRadius, Vector3.up, out var hitInfo, dist) && hitInfo.transform.tag == "Player")
		{
			if (!plat.moving && !plat.done1 && !plat.done2)
			{
				plat.hitTop(base.gameObject);
				toggle = true;
			}
		}
		else
		{
			toggle = false;
		}
	}
}
