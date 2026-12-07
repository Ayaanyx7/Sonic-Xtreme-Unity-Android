using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroPlayer : MonoBehaviour
{
	public RawImage image;

	public VideoClip videoToPlay;

	public AudioClip musicToPlay;

	private VideoPlayer videoPlayer;

	private VideoSource videoSource;

	private AudioSource audioSource;

	private AudioSource m;

	public GameObject menuSprs;

	public GameObject music;

	public GameObject bg;

	public GameObject titleManager;

	public GameObject fadeToBlack;

	public float time;

	public bool pressed;

	public bool skipIntro;

	private MusicController mScr;

	public int skip;

	private bool can_skip;

	private void Start()
	{
		skipIntro = false;
		Application.runInBackground = true;
		m = GetComponent<AudioSource>();
		if (!skipIntro)
		{
			StartCoroutine(playVideo());
		}
		else
		{
			m.Play();
			m.time = 18f;
			can_skip = false;
			fadeToBlack.SetActive(value: true);
			titleManager.SetActive(value: true);
			bg.SetActive(value: true);
			music.SetActive(value: false);
			menuSprs.SetActive(value: true);
		}
		videoPlayer = GetComponent<VideoPlayer>();
		videoPlayer.loopPointReached += EndReached;
		skip = 0;
		can_skip = true;
		time = m.clip.length;
		pressed = false;
		QualitySettings.vSyncCount = 1;
	}

	private void Update()
	{
		PlayerPrefs.HasKey("MusicVolume");
		if (skipIntro)
		{
			return;
		}
		if (videoPlayer.frame == 120 && skip < 1)
		{
			skip++;
		}
		if (videoPlayer.frame == 280 && skip < 2)
		{
			skip++;
		}
		if (videoPlayer.frame == 430 && skip < 3)
		{
			skip++;
		}
		if (videoPlayer.frame == 490 && skip < 4)
		{
			skip++;
		}
		if (videoPlayer.frame == 530 && skip < 5)
		{
			skip++;
			if (m.time < 18f && pressed)
			{
				m.time = 18f;
				can_skip = false;
			}
		}
	}

	private IEnumerator playVideo()
	{
		videoPlayer = base.gameObject.AddComponent<VideoPlayer>();
		audioSource = base.gameObject.AddComponent<AudioSource>();
		videoPlayer.playOnAwake = false;
		audioSource.playOnAwake = false;
		videoPlayer.source = VideoSource.VideoClip;
		videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
		videoPlayer.EnableAudioTrack(0, enabled: true);
		videoPlayer.SetTargetAudioSource(0, audioSource);
		videoPlayer.clip = videoToPlay;
		videoPlayer.Prepare();
		while (!videoPlayer.isPrepared)
		{
			Debug.Log("Preparing Video");
			yield return null;
		}
		Debug.Log("Done Preparing Video");
		image.texture = videoPlayer.texture;
		audioSource.Play();
		m.Play();
		videoPlayer.Play();
		Debug.Log("Playing Video");
		while (videoPlayer.isPlaying)
		{
			Debug.LogWarning("Video Time: " + Mathf.FloorToInt((float)videoPlayer.time));
			yield return null;
		}
		Debug.Log("Done Playing Video");
	}

	public void OnEnterSubmit(InputValue val)
	{
		pressed = true;
		if (val.Get<float>() != 0f && can_skip)
		{
			skip++;
			Skip();
		}
	}

	public void Skip()
	{
		if (skip == 1 && videoPlayer.frame < 120)
		{
			videoPlayer.frame = 120L;
		}
		if (skip == 2 && videoPlayer.frame < 280)
		{
			videoPlayer.frame = 280L;
		}
		if (skip == 3 && videoPlayer.frame < 430)
		{
			videoPlayer.frame = 430L;
		}
		if (skip == 4 && videoPlayer.frame < 490)
		{
			videoPlayer.frame = 490L;
		}
		if (skip == 5 && videoPlayer.frame < 530)
		{
			videoPlayer.frame = 530L;
			m.time = 18f;
			can_skip = false;
		}
	}

	private void EndReached(VideoPlayer vp)
	{
		fadeToBlack.SetActive(value: true);
		titleManager.SetActive(value: true);
		bg.SetActive(value: true);
		music.SetActive(value: false);
		menuSprs.SetActive(value: true);
	}
}
