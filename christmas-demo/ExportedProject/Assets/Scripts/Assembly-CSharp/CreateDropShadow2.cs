using UnityEngine;

public class CreateDropShadow2 : MonoBehaviour
{
	private GameObject parentT;

	private GameObject shadow;

	private SpriteRenderer targetSprite;

	private SpriteRenderer shadowSprite;

	private Animator shadowAnim;

	private Animator spriteAnim;

	public Vector3 offset;

	public Vector3 hitPos;

	public Vector3 up;

	public bool vis;

	public bool rbG;

	public Material darkMat;

	private void Start()
	{
		parentT = new GameObject("ShadowParent");
		parentT.transform.parent = base.transform;
		shadow = new GameObject("Shadow");
		shadow.transform.parent = parentT.transform;
		targetSprite = GetComponent<SpriteRenderer>();
		shadowSprite = shadow.AddComponent<SpriteRenderer>();
		spriteAnim = GetComponent<Animator>();
		shadowSprite.material = targetSprite.material;
		shadowSprite.sprite = targetSprite.sprite;
		shadowSprite.transform.position = base.transform.position + offset;
		parentT.transform.localScale = Vector3.one;
		shadow.transform.localScale = new Vector3(1f, 2f, 1f);
		shadow.transform.forward = Vector3.up;
		shadowSprite.flipY = true;
		shadowSprite.material = darkMat;
	}

	private void Update()
	{
		shadowSprite.sprite = targetSprite.sprite;
		shadowSprite.flipX = targetSprite.flipX;
		if (Physics.Raycast(base.transform.position, Vector3.down, out var hitInfo, 60f, 1))
		{
			vis = true;
			hitPos = hitInfo.point;
			up = hitInfo.normal;
			shadow.transform.position = hitPos + Vector3.forward / 1.5f + up / 8f;
		}
		else
		{
			vis = false;
		}
		if (vis)
		{
			shadowSprite.enabled = true;
		}
		else
		{
			shadowSprite.enabled = false;
		}
	}

	private void FixedUpdate()
	{
		if (rbG)
		{
			shadow.transform.position = hitPos + Vector3.forward / 1.5f + up / 8f;
		}
	}
}
