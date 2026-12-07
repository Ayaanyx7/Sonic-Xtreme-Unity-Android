using UnityEngine;

public class SpeedArrows : MonoBehaviour
{
	public Vector3 dir;

	private Rigidbody rb;

	private Movement move;

	public float spd;

	public bool down;

	public AudioClip sound;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (rb == null)
			{
				rb = other.GetComponent<Rigidbody>();
				move = other.GetComponent<Movement>();
			}
			if (down)
			{
				rb.velocity += dir * spd * 60f * Time.deltaTime;
				return;
			}
			move.moveDir = dir;
			move.spd += spd * 60f * Time.deltaTime;
		}
	}
}
