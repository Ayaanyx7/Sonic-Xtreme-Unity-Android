using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraShader : MonoBehaviour
{
	[SerializeField]
	private Shader shader;

	private Material material;

	private void Awake()
	{
		material = new Material(shader);
		if (PlayerPrefs.GetInt("CAMFILTER") == 1)
		{
			material.SetFloat("_Contrast", 1.1f);
			material.SetFloat("_Saturation", 0.6f);
			material.SetFloat("_Brightness", -0.09f);
		}
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dst)
	{
		Graphics.Blit(src, dst, material);
	}
}
