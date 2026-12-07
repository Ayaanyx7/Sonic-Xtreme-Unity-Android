using System.Collections;
using UnityEngine;

public class TextureAnimation : MonoBehaviour
{
	private Material mat;

	private Renderer rend;

	public int imageCount;

	public float imageSize;

	public float animationSpeed;

	public bool toggle;

	public int index;

	public int offsetStart;

	public int materialIndex;

	private void Start()
	{
		rend = GetComponent<Renderer>();
		mat = rend.material;
		index = offsetStart;
	}

	private void Update()
	{
		if (!toggle)
		{
			toggle = true;
			StartCoroutine(nextFrame());
		}
	}

	private IEnumerator nextFrame()
	{
		yield return new WaitForSeconds(animationSpeed);
		if (index < imageCount)
		{
			index++;
		}
		else
		{
			index = 0;
		}
		toggle = false;
		setTextureOffset();
	}

	private void setTextureOffset()
	{
		mat = rend.materials[materialIndex];
		mat.mainTextureOffset = new Vector2(imageSize * (float)index, 0f);
		rend.materials[materialIndex] = mat;
	}
}
