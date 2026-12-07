using UnityEngine;

public class PlatformAnimationToggle : MonoBehaviour
{
	public Texture unlitTex;

	private TextureAnimation anim;

	private Renderer rend;

	private WaypointPlatform platform;

	private void Start()
	{
		rend = GetComponent<Renderer>();
		anim = GetComponent<TextureAnimation>();
		platform = GetComponent<WaypointPlatform>();
	}

	private void Update()
	{
		if (platform.activated)
		{
			anim.enabled = true;
			return;
		}
		anim.enabled = false;
		Material material = rend.materials[0];
		material.mainTextureOffset = new Vector2(0f, 0f);
		rend.material = material;
	}
}
