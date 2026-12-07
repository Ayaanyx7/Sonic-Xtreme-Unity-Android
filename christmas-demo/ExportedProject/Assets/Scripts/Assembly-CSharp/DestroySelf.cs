using UnityEngine;

public class DestroySelf : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void destroySelf()
	{
		Object.Destroy(base.gameObject);
	}
}
