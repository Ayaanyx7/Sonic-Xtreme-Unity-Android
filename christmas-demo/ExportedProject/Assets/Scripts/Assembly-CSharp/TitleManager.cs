using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
	private AudioSource aud;

	public Transform titleManagerManager;

	private TitleManagerMAX max;

	public int titleState;

	public GameObject titleParent;

	public GameObject optionsParent;

	public bool update;

	public int selectVal;

	public List<Transform> selectObj;

	public List<Transform> selectObjPosition;

	public Transform selectCursor;

	public Vector3 selectOffsetPosition;

	public bool switchOptionToggle;

	private RectTransform rect;

	private bool selected;

	private bool selectHeld;

	public AudioClip s_select;

	public AudioClip s_switch;

	private void Start()
	{
		update = true;
		rect = selectCursor.GetComponent<RectTransform>();
		max = titleManagerManager.GetComponent<TitleManagerMAX>();
		aud = titleManagerManager.GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (aud == null)
		{
			aud = titleManagerManager.GetComponent<AudioSource>();
		}
		max.updateTitleState(0);
		selectionStuff();
		checkSelect();
	}

	private void checkSelect()
	{
		if (selected)
		{
			selectTitleOption();
			selected = false;
			selectHeld = false;
		}
	}

	private void selectionStuff()
	{
		clampSelectVal();
	}

	private void clampSelectVal()
	{
		if (selectVal > selectObj.Count - 1)
		{
			selectVal = 0;
		}
		else if (selectVal < 0)
		{
			selectVal = selectObj.Count - 1;
		}
	}

	private void changeCursorPosition()
	{
		selectObjPosition[selectVal].GetComponent<RectTransform>();
		for (int i = 0; i < selectObj.Count; i++)
		{
			Text component = selectObj[i].GetComponent<Text>();
			Color color = Color.white;
			if (i == selectVal)
			{
				color = Color.yellow;
			}
			component.color = color;
		}
	}

	private void selectTitleOption()
	{
		aud.PlayOneShot(s_select);
		switch (selectVal)
		{
		case 0:
			goToLevelSelect();
			break;
		case 1:
			goToOptions();
			break;
		}
	}

	public void goToTitle()
	{
		titleState = 0;
		max.updateTitleState(titleState);
	}

	public void goToOptions()
	{
		titleState = 1;
		max.updateTitleState(titleState);
	}

	public void goToLevelSelect()
	{
		max.fade = true;
		base.gameObject.SetActive(value: false);
	}

	public void OnMove(InputValue val)
	{
		Vector2 vector = val.Get<Vector2>();
		if (!switchOptionToggle)
		{
			if (vector.y < 0f)
			{
				selectVal++;
			}
			else if (vector.y > 0f)
			{
				selectVal--;
			}
			clampSelectVal();
			changeCursorPosition();
			StartCoroutine(reToggleSelection(2f));
		}
	}

	public IEnumerator reToggleSelection(float sec)
	{
		yield return new WaitForSeconds(sec);
		switchOptionToggle = false;
	}

	public void OnJump(InputValue val)
	{
		if (val.Get<float>() != 0f)
		{
			if (!selectHeld)
			{
				selectHeld = true;
				selected = true;
			}
		}
		else
		{
			selectHeld = false;
		}
	}
}
