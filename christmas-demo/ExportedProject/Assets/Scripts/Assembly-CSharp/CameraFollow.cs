using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	[Range(0.1f, 1f)]
	public float lerpAmount;

	[Range(0.1f, 1f)]
	public float pathLerpAmount;

	public float fov;

	private Camera cam;

	private float initFOV;

	private float lerpMod;

	private Movement move;

	public GameObject player;

	public Transform target;

	private GameObject play;

	public Vector3 offset;

	public Vector3 lookOffset;

	private Vector3 lookDir;

	private Vector3 plrPos;

	private Vector3 defYLook;

	public float realYLook;

	private float lerpYLook;

	private float realLerp;

	private float realFOV;

	private float pathFOV;

	private void Start()
	{
		lookDir = (base.transform.position + base.transform.forward - base.transform.position).normalized;
		defYLook = lookOffset;
		player = GameObject.FindGameObjectWithTag("Player");
		move = player.GetComponent<Movement>();
		int num = -15;
		cam = base.gameObject.GetComponent<Camera>();
		initFOV = fov;
		realFOV = initFOV;
		pathFOV = realFOV + (float)num;
	}

	private void Update()
	{
		initFOV = fov;
		if (move.followingPath)
		{
			realLerp = pathLerpAmount;
			realFOV = pathFOV;
		}
		else
		{
			realLerp = lerpAmount;
			realFOV = initFOV;
		}
		cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, realFOV, 5.4f * Time.deltaTime);
	}

	private void LateUpdate()
	{
	}

	private void FixedUpdate()
	{
		base.transform.forward = lookDir + lookOffset;
		if (!move.isDead)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, player.transform.position + offset, realLerp * 60f * Time.deltaTime);
		}
	}
}
