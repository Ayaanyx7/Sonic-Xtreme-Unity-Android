using UnityEngine;

public class Mips : MonoBehaviour
{
	private Animator anim;

	private CharacterController control;

	private Vector3 moveDirection;

	public float spd;

	public float grav;

	public float bounceSpd;

	public float movementLerp;

	private float yVelocity;

	private void Start()
	{
		control = GetComponent<CharacterController>();
		anim = GetComponentInChildren<Animator>();
	}

	private void Update()
	{
		movement();
		bounceGround();
	}

	private void movement()
	{
		moveDirection = Vector3.Lerp(moveDirection, Vector3.zero, movementLerp * 60f * Time.deltaTime);
		yVelocity -= grav * 60f * Time.deltaTime;
		Vector3 vector = Vector3.up * yVelocity + moveDirection * spd;
		control.Move(vector * 60f * Time.deltaTime);
	}

	private void bounceGround()
	{
		if (Physics.SphereCast(base.transform.position, 0.3f, Vector3.down, out var _, 1.3f) && yVelocity <= 0f)
		{
			yVelocity = bounceSpd;
			moveDirection = new Vector3(Random.Range(-5, 5), 0f, Random.Range(-5, 5));
		}
	}
}
