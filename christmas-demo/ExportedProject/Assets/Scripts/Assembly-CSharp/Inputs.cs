using UnityEngine;
using UnityEngine.InputSystem;

public class Inputs : MonoBehaviour
{
	private UIManager uI;

	private Movement move;

	private Vector3 moveDir;

	private bool jmpPress;

	public bool rollHeld;

	public bool inputAllowed;

	private void Start()
	{
		move = GetComponent<Movement>();
		uI = GetComponent<UIManager>();
	}

	public void allowMove()
	{
		inputAllowed = true;
	}

	private void Update()
	{
		if (rollHeld)
		{
			move.canRollAccelerate = true;
			move.setRoll();
		}
		else
		{
			move.canRollAccelerate = false;
		}
	}

	public void OnMove(InputValue input)
	{
		if (inputAllowed)
		{
			Vector2 vector = input.Get<Vector2>();
			moveDir = new Vector3(vector.x, 0f, vector.y);
			if (vector.y < 0f)
			{
				uI.pauseUp();
			}
			else if (vector.y > 0f)
			{
				uI.pauseDown();
			}
		}
	}

	private void setInputs()
	{
	}

	public Vector3 getMoveDir()
	{
		return moveDir;
	}

	public void OnJump(InputValue input)
	{
		if (!inputAllowed || move.followingPath)
		{
			return;
		}
		float num = input.Get<float>();
		if (!uI.paused)
		{
			if (num != 0f)
			{
				if (!jmpPress)
				{
					jmpPress = true;
					move.setJmp();
				}
			}
			else
			{
				if (jmpPress)
				{
					move.setReleaseJmp();
				}
				jmpPress = false;
			}
		}
		else if (num != 0f)
		{
			uI.selectPauseOption();
		}
	}

	public void OnSpindash(InputValue input)
	{
		if (inputAllowed && !move.followingPath && !uI.paused)
		{
			float num = input.Get<float>();
			if (num != 0f)
			{
				move.setSpindash();
			}
			if (num == 0f && move.spinDash)
			{
				move.releaseSpindash();
			}
		}
	}

	public void OnRoll(InputValue input)
	{
		if (!inputAllowed || move.followingPath || uI.paused)
		{
			return;
		}
		float num = input.Get<float>();
		Debug.Log(num);
		if (num != 0f)
		{
			if (!move.isRoll)
			{
				rollHeld = true;
			}
			return;
		}
		if (rollHeld && move.accelerateRoll && move.isRoll)
		{
			move.isRoll = false;
		}
		move.isRoll = false;
		rollHeld = false;
	}

	public void OnEnterSubmit(InputValue value)
	{
		if (inputAllowed && value.Get<float>() != 0f)
		{
			if (!uI.paused)
			{
				uI.setPause();
			}
			else
			{
				uI.selectPauseOption();
			}
		}
	}
}
