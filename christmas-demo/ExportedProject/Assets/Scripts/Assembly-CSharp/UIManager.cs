using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public Transform playerSprite;

	private Animations anim;

	public Transform pauseParent;

	public Transform pauseCursor;

	public Transform cursorPos1;

	public Transform cursorPos2;

	public int pauseIndex;

	private Movement move;

	public int ringCount;

	public GameObject ringCountObj;

	private Text ringCountTxt;

	public int hatCount;

	public GameObject hatCountObj;

	private Text hatCountTxt;

	public GameObject timerObj;

	private Text timerTxt;

	public int timeLeft;

	public bool tickToggle;

	public bool dieToggle;

	public bool paused;

	private void Start()
	{
		timerTxt = timerObj.GetComponent<Text>();
		ringCountTxt = ringCountObj.GetComponent<Text>();
		hatCountTxt = hatCountObj.GetComponent<Text>();
		move = GetComponent<Movement>();
		anim = playerSprite.GetComponent<Animations>();
	}

	private void Update()
	{
		pause();
		ringCountTxt.text = ringCount.ToString();
		hatCountTxt.text = hatCount.ToString();
		int num = Mathf.FloorToInt(timeLeft / 60);
		int num2 = Mathf.FloorToInt(timeLeft % 60);
		timerTxt.text = num.ToString("00") + ":" + num2.ToString("00");
		if (timeLeft > 0)
		{
			if (!tickToggle)
			{
				tickToggle = true;
			}
		}
		else if (!dieToggle)
		{
			move.Die(0);
			dieToggle = true;
		}
	}

	public void pause()
	{
		switch (pauseIndex)
		{
		case 0:
			pauseCursor.position = cursorPos1.position;
			break;
		case 1:
			pauseCursor.position = cursorPos2.position;
			break;
		}
	}

	public void pauseUp()
	{
		_ = paused;
	}

	public void pauseDown()
	{
		_ = paused;
	}

	public void selectPauseOption()
	{
		switch (pauseIndex)
		{
		case 0:
			setPause();
			break;
		case 1:
			exitGame();
			break;
		}
	}

	private void exitGame()
	{
		GameObject.FindGameObjectWithTag("LevelManager").GetComponent<LevelManager>().fadeOut(1);
		Time.timeScale = 1f;
		base.gameObject.SetActive(value: false);
	}

	private void clampPauseIndex()
	{
		if (pauseIndex > 1)
		{
			pauseIndex = 0;
		}
		else if (pauseIndex < 0)
		{
			pauseIndex = 1;
		}
	}

	public void setPause()
	{
		paused = !paused;
		pauseUpdate();
	}

	public void pauseUpdate()
	{
		if (paused)
		{
			pauseParent.gameObject.SetActive(value: true);
			anim.enabled = false;
			Time.timeScale = 0f;
		}
		else
		{
			pauseParent.gameObject.SetActive(value: false);
			anim.enabled = true;
			Time.timeScale = 1f;
		}
	}

	private IEnumerator tickDown()
	{
		timeLeft--;
		yield return new WaitForSeconds(1f);
		tickToggle = false;
	}
}
