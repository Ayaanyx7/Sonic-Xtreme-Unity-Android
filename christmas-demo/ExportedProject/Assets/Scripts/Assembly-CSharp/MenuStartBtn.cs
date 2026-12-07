using UnityEngine;
using UnityEngine.InputSystem;

public class MenuStartBtn : MonoBehaviour
{
	public AudioSource playerAudio;

	public AudioClip entersfx;

	public Animator FadeAnim;

	private Animator anim;

	private void Start()
	{
		anim = GetComponent<Animator>();
	}

	public void Enter(InputAction.CallbackContext context)
	{
		if (context.ReadValueAsButton())
		{
			anim.SetBool("IsEntered", value: true);
		}
	}

	public void HandleSounds()
	{
		playerAudio.clip = entersfx;
		playerAudio.loop = false;
		playerAudio.Play();
	}

	public void InvokeFadeOut()
	{
		FadeAnim.SetBool("IsFadeOut", value: true);
	}
}
