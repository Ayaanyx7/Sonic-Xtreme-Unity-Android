using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SAGELevelSelect : MonoBehaviour
{
	public Transform completionSymbol;

	private AudioSource aud;

	public Transform fadeWhite;

	public Transform titleText;

	private Image titleImg;

	private Image fadeWhiteImg;

	private Camera cam;

	public List<Transform> planets;

	public List<Sprite> planetNameSprites;

	public int index;

	private Vector3 pos;

	private Vector2 move;

	public float dist;

	[Range(0f, 1f)]
	public float lerpPos;

	private bool inputHeld;

	private bool canSelect;

	public float scale;

	public AudioClip s_selectLevel;

	private void Start()
	{
		scale = 1f;
		canSelect = true;
		cam = Camera.main;
		fadeWhiteImg = fadeWhite.GetComponent<Image>();
		titleImg = titleText.GetComponent<Image>();
		aud = GetComponent<AudioSource>();
		initLevelComplete();
		createCompletionSonic();
	}

	private void initLevelComplete()
	{
		if (!PlayerPrefs.HasKey("JG_COMPLETE"))
		{
			PlayerPrefs.SetInt("CompletedLevels", 0);
			PlayerPrefs.SetInt("JG_COMPLETE", 0);
			PlayerPrefs.SetInt("CF_COMPLETE", 0);
			PlayerPrefs.SetInt("RS_COMPLETE", 0);
			PlayerPrefs.SetInt("DE_COMPLETE", 0);
		}
	}

	private void createCompletionSonic()
	{
		PlayerPrefs.GetInt("CompletedLevels");
		int num = PlayerPrefs.GetInt("JG_COMPLETE");
		int num2 = PlayerPrefs.GetInt("CF_COMPLETE");
		int num3 = PlayerPrefs.GetInt("RS_COMPLETE");
		int num4 = PlayerPrefs.GetInt("DE_COMPLETE");
		Vector3 vector = Vector3.up * 1.5f + Vector3.left / 1.25f;
		if (num == 1)
		{
			Object.Instantiate(completionSymbol, planets[0].position + vector, completionSymbol.rotation, null);
		}
		if (num2 == 1)
		{
			Object.Instantiate(completionSymbol, planets[1].position + vector, completionSymbol.rotation, null);
		}
		if (num3 == 1)
		{
			Object.Instantiate(completionSymbol, planets[2].position + vector, completionSymbol.rotation, null);
		}
		if (num4 == 1)
		{
			Object.Instantiate(completionSymbol, planets[3].position + vector, completionSymbol.rotation, null);
		}
	}

	private void Update()
	{
		clampIndex();
		Transform transform = planets[index];
		pos = transform.position - Vector3.forward * dist + Vector3.up;
		cam.transform.position = Vector3.Lerp(cam.transform.position, pos, lerpPos * 60f * Time.deltaTime);
		Vector3 b = cam.WorldToScreenPoint(transform.position + Vector3.up * 2f);
		titleText.position = Vector3.Lerp(titleText.position, b, 54f * Time.deltaTime);
		if (!canSelect)
		{
			planets[index].transform.localScale = Vector3.one * scale;
			scale += 6f * Time.deltaTime;
			Color color = fadeWhiteImg.color;
			color.a = Mathf.Lerp(color.a, 1f, 6f * Time.deltaTime);
			fadeWhiteImg.color = color;
			if (color.a > 0.98f)
			{
				SceneManager.LoadScene(index + 2);
			}
		}
	}

	private void OnMove(InputValue input)
	{
		move = input.Get<Vector2>();
		if (!canSelect)
		{
			return;
		}
		if (move.x != 0f)
		{
			if (!inputHeld)
			{
				if (move.x > 0f)
				{
					index++;
				}
				else
				{
					index--;
				}
				clampIndex();
				updateTitleSprite();
			}
			inputHeld = true;
		}
		else
		{
			inputHeld = false;
		}
	}

	private void updateTitleSprite()
	{
		titleImg.sprite = planetNameSprites[index];
	}

	private void clampIndex()
	{
		index = Mathf.Clamp(index, 0, planets.Count - 1);
	}

	private void playLevel()
	{
		titleText.gameObject.SetActive(value: false);
		canSelect = false;
	}

	public void OnJump(InputValue input)
	{
		if (input.Get<float>() != 0f && canSelect)
		{
			playLevel();
			aud.PlayOneShot(s_selectLevel);
		}
	}

	public void OnEnter(InputValue input)
	{
		input.Get<float>();
	}

	public void OnBack(InputValue input)
	{
		if (input.Get<float>() != 0f)
		{
			SceneManager.LoadScene(0);
		}
	}
}
