using UnityEngine;

public class CanvasUIManager : MonoBehaviour
{
	public GameObject bgObj;

	private SpriteRenderer bgSprite;

	private LevelManager manage;

	private void Start()
	{
		setupBackground();
	}

	private void setupBackground()
	{
		manage = GameObject.FindGameObjectWithTag("LevelManager").GetComponent<LevelManager>();
		bgObj.GetComponent<Renderer>().material.mainTexture = manage.backgroundImage;
	}

	private void Update()
	{
	}
}
