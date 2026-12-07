using UnityEngine;

public class cf_buttonActivate : MonoBehaviour
{
	public Transform blockParent;

	private void Start()
	{
		blockParent.gameObject.SetActive(value: false);
	}

	private void Update()
	{
	}

	public void activate()
	{
		blockParent.gameObject.SetActive(value: true);
	}
}
