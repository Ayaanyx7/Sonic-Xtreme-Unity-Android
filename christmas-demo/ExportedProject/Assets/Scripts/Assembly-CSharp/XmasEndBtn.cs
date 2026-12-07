using UnityEngine;
using UnityEngine.InputSystem;

public class XmasEndBtn : MonoBehaviour
{
	public Animator FadeAnim;

	public bool IsEnterReady;

	public void Enter(InputAction.CallbackContext context)
	{
		if (context.ReadValueAsButton() && IsEnterReady)
		{
			FadeAnim.SetBool("IsFadeOut", value: true);
		}
	}
}
