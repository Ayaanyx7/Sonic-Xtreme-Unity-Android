using System.Collections;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
	private Camera cam;

	public bool flip;

	private bool startR;

	private void Start()
	{
		StartCoroutine(waitToStart(0.05f));
	}

	private void Update()
	{
		if (startR)
		{
			if (!flip)
			{
				base.transform.LookAt(cam.transform.position);
			}
			else
			{
				base.transform.LookAt(-cam.transform.position);
			}
		}
	}

	private IEnumerator waitToStart(float sec)
	{
		yield return new WaitForSeconds(sec);
		cam = Camera.main;
		startR = true;
	}
}
