using UnityEngine;

public class BossGem : MonoBehaviour
{
	public float RotateSpeed = 60f;

	private void Update()
	{
		base.transform.Rotate(Vector3.right * RotateSpeed * Time.deltaTime);
	}
}
