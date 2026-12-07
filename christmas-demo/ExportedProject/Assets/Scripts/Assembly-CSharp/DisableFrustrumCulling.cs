using UnityEngine;

public class DisableFrustrumCulling : MonoBehaviour
{
	private Camera cam;

	private void Start()
	{
	}

	private void Awake()
	{
		cam = Camera.main;
	}

	private void OnPreCull()
	{
		cam.cullingMatrix = Matrix4x4.Ortho(-99999f, 99999f, -99999f, 99999f, 0.001f, 99999f) * Matrix4x4.Translate(Vector3.forward * -99999f / 2f) * cam.worldToCameraMatrix;
	}

	private void OnDisable()
	{
		cam.ResetCullingMatrix();
	}
}
