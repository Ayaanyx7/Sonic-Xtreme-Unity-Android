using UnityEngine;

public class HelperContact : MonoBehaviour
{
	public float distance = 5f;

	public GameObject Sign;

	private void Update()
	{
		Vector3 position = GameObject.FindGameObjectWithTag("Player").transform.position;
		Sign.SetActive(Vector3.Distance(base.transform.position, position) <= distance);
	}
}
