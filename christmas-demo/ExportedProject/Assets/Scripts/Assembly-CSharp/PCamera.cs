using UnityEngine;

public class PCamera : MonoBehaviour
{
	public Vector3 offset;

	public Vector3 lookOffset;

	public float lerp;

	public float YSkew;

	public float ZFOV = 0.5f;

	private Vector3 lookDir;

	private GameObject player;

	private Camera cam;

	private void Start()
	{
		lookDir = (base.transform.position + base.transform.forward - base.transform.position).normalized;
		player = GameObject.FindGameObjectWithTag("Player");
		cam = GetComponent<Camera>();
	}

	private void Update()
	{
		cam.projectionMatrix = PerspectiveOffCenter((float)Screen.width / (float)Screen.height, -1f, 1f, -1f + YSkew, 1f + YSkew, ZFOV, cam.nearClipPlane, cam.farClipPlane);
	}

	private void FixedUpdate()
	{
		base.transform.forward = lookDir + lookOffset;
		base.transform.position = Vector3.Lerp(base.transform.position, player.transform.position + offset, lerp * 60f * Time.deltaTime);
	}

	private static Matrix4x4 PerspectiveOffCenter(float aspect, float left, float right, float bottom, float top, float dist, float near, float far)
	{
		left *= aspect;
		right *= aspect;
		float value = 2f * dist / (right - left);
		float value2 = 2f * dist / (top - bottom);
		float value3 = (right + left) / (right - left);
		float value4 = (top + bottom) / (top - bottom);
		float value5 = (0f - (far + near)) / (far - near);
		float value6 = (0f - 2f * far * near) / (far - near);
		float value7 = -1f;
		return new Matrix4x4
		{
			[0, 0] = value,
			[0, 1] = 0f,
			[0, 2] = value3,
			[0, 3] = 0f,
			[1, 0] = 0f,
			[1, 1] = value2,
			[1, 2] = value4,
			[1, 3] = 0f,
			[2, 0] = 0f,
			[2, 1] = 0f,
			[2, 2] = value5,
			[2, 3] = value6,
			[3, 0] = 0f,
			[3, 1] = 0f,
			[3, 2] = value7,
			[3, 3] = 0f
		};
	}
}
