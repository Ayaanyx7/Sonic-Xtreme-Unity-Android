using UnityEngine;

public class MenuSkyRotation : MonoBehaviour
{
	public float RotSpeed = 20f;

	private void Update()
	{
		base.transform.Rotate(Vector3.up * RotSpeed * Time.deltaTime);
	}
}
