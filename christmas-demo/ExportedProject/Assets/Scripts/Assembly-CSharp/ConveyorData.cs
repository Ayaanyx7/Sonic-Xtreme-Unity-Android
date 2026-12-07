using UnityEngine;

public class ConveyorData : MonoBehaviour
{
	public Vector3 pushDir;

	public float spd;

	public Vector3 getDir()
	{
		return pushDir;
	}
}
