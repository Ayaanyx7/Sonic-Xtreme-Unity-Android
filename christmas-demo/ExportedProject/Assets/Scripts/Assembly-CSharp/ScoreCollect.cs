using System.Collections;
using UnityEngine;

public class ScoreCollect : MonoBehaviour
{
	private Renderer rend;

	private TextureAnimation textureAnim;

	private Collider coll;

	private bool collected;

	private void Start()
	{
		rend = GetComponent<Renderer>();
		coll = GetComponent<Collider>();
		textureAnim = GetComponent<TextureAnimation>();
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (collected)
		{
			base.transform.position += Vector3.up * 0.75f * Time.deltaTime;
			if (!textureAnim.enabled)
			{
				textureAnim.enabled = true;
			}
		}
	}

	public void collect()
	{
		coll.enabled = false;
		collected = true;
		StartCoroutine(destroyTimer(2.5f));
		Material material = rend.material;
		Color color = material.color;
		color.a /= 2f;
		material.color = color;
		rend.material = material;
	}

	private IEnumerator destroyTimer(float time)
	{
		yield return new WaitForSeconds(time);
		Object.Destroy(base.gameObject);
	}
}
