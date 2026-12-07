using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PUI : MonoBehaviour
{
	private int ringCount;

	public Text ringCountTxt;

	public Text timerTxt;

	public int timeLeft = 300;

	public bool tickToggle;

	private void Start()
	{
	}

	private void Update()
	{
		int num = Mathf.FloorToInt(timeLeft / 60);
		int num2 = Mathf.FloorToInt(timeLeft % 60);
		timerTxt.text = num.ToString("00") + ":" + num2.ToString("00");
		ringCountTxt.text = ringCount.ToString();
		if (timeLeft > 0 && !tickToggle)
		{
			tickToggle = true;
			StartCoroutine(tickDown());
		}
	}

	private IEnumerator tickDown()
	{
		timeLeft--;
		yield return new WaitForSeconds(1f);
		tickToggle = false;
	}

	public int returnRingCount()
	{
		return ringCount;
	}

	public void setRingCount(int val)
	{
		ringCount = val;
	}

	public void addRingCount(int val)
	{
		ringCount += val;
	}
}
