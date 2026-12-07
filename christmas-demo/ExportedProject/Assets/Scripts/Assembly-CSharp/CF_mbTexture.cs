using UnityEngine;

public class CF_mbTexture : MonoBehaviour
{
	private WaypointPlatform plat;

	private Renderer rend;

	public Texture left;

	public Texture right;

	private int matIndex = 2;

	private void Start()
	{
		plat = GetComponent<WaypointPlatform>();
		rend = GetComponent<Renderer>();
	}

	private void Update()
	{
		Material material = rend.materials[matIndex];
		if (plat.index == 1)
		{
			material.mainTexture = left;
		}
		else
		{
			material.mainTexture = right;
		}
		rend.materials[matIndex] = material;
	}
}
