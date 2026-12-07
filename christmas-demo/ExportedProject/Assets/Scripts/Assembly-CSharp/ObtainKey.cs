using UnityEngine;

public class ObtainKey : MonoBehaviour
{
	private AudioSource aud;

	public Transform scoreObj;

	public Transform door;

	private void Start()
	{
		aud = GetComponent<AudioSource>();
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.transform.tag == "Player")
		{
			Movement component = other.transform.GetComponent<Movement>();
			component.ground = false;
			component.setVelocity(Vector3.up * 12f * 60f * Time.deltaTime);
			Object.Instantiate(scoreObj.gameObject, base.transform.position, scoreObj.rotation, null);
			Object.Destroy(door.gameObject);
			Object.Destroy(base.gameObject);
		}
	}
}
