using UnityEngine;

public class PVisualPlayer : MonoBehaviour
{
	private Camera cam;

	private PPhysics movement;

	private GameObject player;

	public Transform target;

	public float rotationLerp;

	private Vector3 offset;

	public Vector3 posOffset;

	public float height;

	private Vector3 upDir;

	private Quaternion rot;

	private void Start()
	{
		cam = Camera.main;
		player = GameObject.FindGameObjectWithTag("Player");
		rot = base.transform.rotation;
		movement = player.GetComponent<PPhysics>();
		offset = player.transform.position - base.transform.position;
	}

	private void Update()
	{
		upDir = Vector3.Lerp(upDir, movement.groundNormal, rotationLerp * 60f * Time.deltaTime);
		Vector3 forward = Vector3.forward;
		upDir = new Vector3(upDir.x, upDir.y, 0f);
		base.transform.rotation = Quaternion.LookRotation(forward, upDir);
		new Vector3(upDir.x, upDir.y, 0f);
	}

	private void FixedUpdate()
	{
	}
}
