using UnityEngine;

public class DropShadow : MonoBehaviour
{
	private Vector3 normal;

	private GameObject shadow;

	public LayerMask mask;

	public Material shadowMat;

	private Vector3 hitPos;

	public bool isPlayer;

	private void Start()
	{
		Quaternion rotation = Quaternion.FromToRotation(base.transform.forward, Vector3.up);
		shadow = Object.Instantiate(base.gameObject, base.transform.position, rotation, base.transform);
		shadow.GetComponent<DropShadow>().enabled = false;
		shadow.GetComponent<Collider>().enabled = false;
		shadow.GetComponent<LookAtCamera>().enabled = false;
		Renderer component = shadow.GetComponent<Renderer>();
		Material material = component.material;
		shadowMat.mainTexture = material.mainTexture;
		Material material2 = shadowMat;
		material2.color = Color.black;
		shadowMat = material2;
		component.material = shadowMat;
		shadow.tag = "Untagged";
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		updateOrientation();
	}

	private void updateOrientation()
	{
		sendRay();
		Quaternion rotation = Quaternion.FromToRotation(Vector3.forward, Vector3.up);
		shadow.transform.rotation = rotation;
		shadow.transform.position = hitPos + Vector3.up * 0.25f;
	}

	private void sendRay()
	{
		if (Physics.Raycast(base.transform.position, -Vector3.up, out var hitInfo, 1000f, mask) && hitInfo.transform.tag == "Untagged")
		{
			hitPos = hitInfo.point;
			normal = hitInfo.normal;
		}
	}
}
