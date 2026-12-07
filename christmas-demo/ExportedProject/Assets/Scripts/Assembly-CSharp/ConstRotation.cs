using UnityEngine;

public class ConstRotation : MonoBehaviour
{
	public Vector3 dir;

	public float rotSpd;

	private void Start()
	{
	}

	private void Update()
	{
		base.transform.Rotate(dir * rotSpd * 60f * Time.deltaTime);
	}
}
