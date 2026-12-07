using UnityEngine;

public class CreateDropShadow : MonoBehaviour
{
	public LayerMask mask;

	public GameObject parentT;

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

	private Vector3 pos;

	private void Start()
	{
		createShadow();
	}

	private void createShadow()
	{
		shadow = new GameObject("Shadow");
		shadow.transform.parent = parentT.transform;
		targetSprite = GetComponent<SpriteRenderer>();
		shadowSprite = shadow.AddComponent<SpriteRenderer>();
		spriteAnim = GetComponent<Animator>();
		shadowSprite.material = targetSprite.material;
		shadowSprite.sprite = targetSprite.sprite;
		shadowSprite.transform.position = base.transform.position + offset;
		shadow.transform.forward = Vector3.up;
		shadowSprite.flipY = true;
		shadowSprite.material = darkMat;
		parentT.layer = 2;
		shadow.layer = 2;
		shadowSprite.transform.localScale = Vector3.one;
	}

	private void Update()
	{
		pos = hitPos + offset;
		groundDetect();
		shadowSprite.sprite = targetSprite.sprite;
		shadowSprite.flipX = targetSprite.flipX;
		if (vis)
		{
			shadowSprite.enabled = true;
		}
		else
		{
			shadowSprite.enabled = false;
		}
	}

	private void groundDetect()
	{
		if (Physics.SphereCast(base.transform.position, 0.25f, -base.transform.up, out var hitInfo, 16f, mask))
		{
			hitPos = hitInfo.point;
			vis = true;
		}
		else
		{
			vis = false;
		}
	}

	public void retrieveGroundInfo(bool ground, RaycastHit hit)
	{
		if (ground)
		{
			vis = true;
			hitPos = hit.point;
			up = hit.normal;
		}
		else
		{
			vis = false;
		}
	}

	private void FixedUpdate()
	{
		pos = hitPos + offset;
		shadow.transform.position = pos;
	}
}
