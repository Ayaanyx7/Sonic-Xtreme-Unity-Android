using UnityEngine;

public class VisualPlayer : MonoBehaviour
{
	private Camera cam;

	private Movement movement;

	private GameObject player;

	public Transform target;

	private Vector3 offset;

	public Vector3 posOffset;

	private Vector3 upDir;

	private Quaternion rot;

	private void Start()
	{
		cam = Camera.main;
		player = GameObject.FindGameObjectWithTag("Player");
		rot = base.transform.rotation;
		movement = player.GetComponent<Movement>();
		offset = player.transform.position - base.transform.position;
	}

	private void Update()
	{
		base.transform.position = player.transform.position + posOffset;
		if (!movement.followingPath)
		{
			upDir = Vector3.Lerp(upDir, player.transform.up, 9f * Time.deltaTime);
		}
		else
		{
			upDir = Vector3.Lerp(upDir, Vector3.up, 9f * Time.deltaTime);
		}
		Vector3 forward = base.transform.position - cam.transform.position;
		forward += Vector3.forward;
		base.transform.forward = forward;
		upDir = new Vector3(upDir.x, upDir.y, 0f);
		base.transform.rotation = Quaternion.LookRotation(forward, upDir);
		new Vector3(upDir.x, upDir.y, 0f);
	}

	private void FixedUpdate()
	{
		base.transform.position = player.transform.position + posOffset;
	}
}
