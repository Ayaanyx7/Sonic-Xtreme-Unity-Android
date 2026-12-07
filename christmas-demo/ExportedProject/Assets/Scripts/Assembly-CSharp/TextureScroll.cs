using UnityEngine;

public class TextureScroll : MonoBehaviour
{
	public float scrollSpd;

	private Renderer rend;

	private float offset;

	public Vector2 dir;

	public int matIndex;

	private void Start()
	{
		rend = GetComponent<Renderer>();
	}

	private void Update()
	{
		if (offset > 10f)
		{
			offset = 0f;
		}
		offset += scrollSpd * 60f * Time.deltaTime;
		rend.materials[matIndex].mainTextureOffset = dir * offset;
	}
}
