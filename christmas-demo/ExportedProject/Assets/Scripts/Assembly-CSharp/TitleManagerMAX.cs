using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManagerMAX : MonoBehaviour
{
	private AudioSource aud;

	public Transform fadeObj;

	public Image fadeToBlack;

	public Transform titleManagerP;

	private TitleManager m;

	private bool update;

	public bool fade;

	private float colA;

	private void Start()
	{
		aud = GetComponent<AudioSource>();
		m = titleManagerP.GetComponent<TitleManager>();
		updateTitleState(0);
		fadeToBlack = fadeObj.GetComponent<Image>();
		if (!PlayerPrefs.HasKey("SeenCredits"))
		{
			PlayerPrefs.SetInt("SeenCredits", 0);
		}
	}

	private void Update()
	{
		if (PlayerPrefs.HasKey("MusicVolume"))
		{
			aud.volume = PlayerPrefs.GetFloat("MusicVolume");
		}
		else
		{
			aud.volume = 1f;
		}
		if (fade)
		{
			Color color = fadeToBlack.color;
			color.a = Mathf.Lerp(color.a, 1f, 6f * Time.deltaTime);
			fadeToBlack.color = color;
			if (color.a > 0.98f)
			{
				SceneManager.LoadScene(1);
			}
		}
	}

	public void updateTitleState(int stateNum)
	{
		if (stateNum == 0)
		{
			m.titleParent.SetActive(value: true);
			m.optionsParent.SetActive(value: false);
		}
		else
		{
			m.titleParent.SetActive(value: false);
			m.optionsParent.SetActive(value: true);
		}
		m.update = false;
	}
}
