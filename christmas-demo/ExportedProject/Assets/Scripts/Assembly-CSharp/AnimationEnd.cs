using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationEnd : MonoBehaviour
{
	public GameObject fadeToBlack;

	public bool pressed;

	private void Start()
	{
		pressed = false;
	}

	private void Update()
	{
	}

	public void OnEnterSubmit(InputValue val)
	{
		val.Get<float>();
		if (!pressed)
		{
			fadeToBlack.SetActive(value: true);
			pressed = true;
		}
	}

	private void animEnd()
	{
		fadeToBlack.SetActive(value: true);
	}
}
