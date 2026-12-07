using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PInputs : MonoBehaviour
{
	private PPhysics phys;

	private Vector3 move;

	private bool jmpRelease;

	private void Start()
	{
		phys = GetComponent<PPhysics>();
	}

	public void OnMove(InputValue input)
	{
		Vector2 vector = input.Get<Vector2>();
		move = new Vector3(vector.x, 0f, vector.y);
	}

	public Vector3 returnMoveDir()
	{
		return move;
	}

	public void OnJump(InputValue input)
	{
		if (input.Get<float>() != 0f)
		{
			if ((phys.ground || phys.jumpCount < 2) && !jmpRelease)
			{
				phys.setJump(set: true);
				jmpRelease = true;
			}
			return;
		}
		phys.setJump(set: false);
		if (!phys.ground && phys.returnJump() && phys.returnVelocity().y > phys.jmpSpd / 1.2f)
		{
			phys.setReleaseJump(set: true);
		}
		jmpRelease = false;
	}

	public void OnSpindash(InputValue val)
	{
		if (val.Get<float>() != 0f)
		{
			if (phys.returnGround())
			{
				phys.setSpinCharge(set: true);
			}
			return;
		}
		if (phys.returnSpinCharge())
		{
			phys.actSpinDash();
		}
		phys.setSpinCharge(set: false);
	}

	public void OnDebugRestart(InputValue val)
	{
		if (val.Get<float>() != 0f)
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
}
