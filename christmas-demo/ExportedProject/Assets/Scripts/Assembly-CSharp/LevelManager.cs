using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
	private AudioSource aud;

	public GameObject playerObjectsPrefab;

	private int timeLeft;

	private int min;

	private int sec;

	private Transform player;

	private Transform playerStart;

	private Inputs plrInput;

	public Texture backgroundImage;

	public Sprite titleCardName;

	public Sprite titleCardAct;

	public bool next;

	private GameObject fadeObj;

	private Image fadeImg;

	private GameObject bgObj;

	private bool fadeToggle;

	private bool doesFade;

	public float fadeValue;

	private bool tickToggle;

	private bool dieToggle;

	private bool restartOnFadeOut;

	private int sceneIndexGoTo;

	private void Start()
	{
		aud = GetComponent<AudioSource>();
		if (PlayerPrefs.HasKey("MusicVolume"))
		{
			aud.volume = PlayerPrefs.GetFloat("MusicVolume");
		}
		else
		{
			aud.volume = 1f;
		}
		timeLeft = 10;
		Object.Instantiate(playerObjectsPrefab, Vector3.zero, playerObjectsPrefab.transform.rotation);
		player = GameObject.FindGameObjectWithTag("Player").transform;
		plrInput = player.GetComponent<Inputs>();
		playerStart = GameObject.FindGameObjectWithTag("PlayerStart").transform;
		playerStart.GetComponent<Renderer>().enabled = false;
		player.transform.position = playerStart.transform.position;
		fadeObj = GameObject.FindGameObjectWithTag("FadeGraphic");
		fadeImg = fadeObj.GetComponent<Image>();
		fadeValue = 1f;
		StartCoroutine(timer(0.5f));
		Invoke("startMovePlayer", 0.5f);
		next = true;
	}

	private void startMovePlayer()
	{
		plrInput.inputAllowed = true;
	}

	private void Update()
	{
		if (fadeToggle)
		{
			fadeValue = Mathf.Lerp(fadeValue, -0.01f, 1.5f * Time.deltaTime);
		}
		else
		{
			fadeValue = Mathf.Lerp(fadeValue, 1.01f, 1.5f * Time.deltaTime);
		}
		if (fadeValue < 1.01f && fadeValue > -0.01f)
		{
			Color color = fadeImg.color;
			color.a = fadeValue;
			fadeImg.color = color;
		}
		else
		{
			doesFade = false;
		}
		if (restartOnFadeOut && (double)fadeValue >= 0.99)
		{
			if (next)
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
			}
			else
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			}
			base.enabled = false;
		}
	}

	private void levelStart()
	{
	}

	public void fadeIn()
	{
		fadeToggle = true;
		doesFade = true;
	}

	public void fadeOut(int sceneIndex)
	{
		fadeToggle = false;
		doesFade = true;
		restartOnFadeOut = true;
		sceneIndexGoTo = sceneIndex;
	}

	private IEnumerator timer(float sec)
	{
		yield return new WaitForSeconds(sec);
		fadeIn();
	}
}
