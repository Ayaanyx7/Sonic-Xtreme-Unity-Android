using UnityEngine;

public class waterDrop : MonoBehaviour
{
	private float speed;

	public GameObject waterRipple;

	public GameObject gameobject;

	private void Start()
	{
		speed = 12f;
	}

	private void Update()
	{
		base.transform.position += Vector3.down * Time.deltaTime * speed;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Die"))
		{
			Vector3 position = other.gameObject.GetComponent<Collider>().ClosestPointOnBounds(base.transform.position) + Vector3.up * 0.05f;
			Object.Instantiate(waterRipple, position, base.transform.rotation * Quaternion.Euler(90f, 0f, 0f)).transform.parent = null;
			Object.Destroy(base.gameObject);
		}
	}
}
