using System.Collections.Generic;
using UnityEngine;

public class PAnimations : MonoBehaviour
{
	private SpriteRenderer rend;

	private PPhysics movement;

	private GameObject player;

	public GameObject dumPlayer;

	private Animator anim;

	private Vector3 dir;

	private Vector3 movePrev;

	public int moveDirState;

	public int state;

	public List<Vector3> dirs;

	public string stateName;

	public bool xFlip;

	private bool isSinking;

	private bool stop;

	private void Start()
	{
		rend = GetComponent<SpriteRenderer>();
		player = GameObject.FindGameObjectWithTag("Player");
		movement = player.GetComponent<PPhysics>();
		anim = GetComponent<Animator>();
		initList();
	}

	private void Update()
	{
		if (!stop)
		{
			if (movement.move != Vector3.zero)
			{
				movePrev = movement.move;
			}
			setVariables();
			setAnimations();
			flip();
			setSpeeds();
		}
		else
		{
			anim.speed = 1f;
		}
	}

	private void flip()
	{
		int num = moveDirState;
		if (num == 1 || num == 4 || num == 7)
		{
			xFlip = true;
		}
		else
		{
			xFlip = false;
		}
		if (xFlip)
		{
			rend.flipX = true;
		}
		else
		{
			rend.flipX = false;
		}
	}

	private void setSpeeds()
	{
		if (stateName == "run")
		{
			anim.speed = Mathf.Clamp(movement.returnVelocityMagnitude() / 24f, 0.118f, 0.95f);
		}
		else if (stateName == "spinDash")
		{
			anim.speed = Mathf.Clamp(movement.spinChargeAmt / 50f, 0.1f, 2f);
		}
		else if (stateName == "ball")
		{
			anim.speed = 0.5f;
			anim.speed = Mathf.Clamp(movement.returnVelocityMagnitude() / 12f, 0.15f, 0.8f);
		}
		else
		{
			anim.speed = 0.5f;
		}
	}

	private void setAnimations()
	{
		float spd = movement.spd;
		if (movement.ground)
		{
			if (movement.spinCharging)
			{
				stateName = "spinDash";
				string text = findDirectionAnim();
				anim.Play(text);
				state = 2;
			}
			else if (movement.isRolling)
			{
				stateName = "ball";
				string text2 = findDirectionAnim();
				anim.Play(text2);
				state = 2;
			}
			else if (spd < 0.5f)
			{
				stateName = "idle";
				string text3 = findDirectionAnim();
				anim.Play(text3);
				state = 0;
			}
			else if (spd >= 0.5f && spd < movement.maxSpd - 1f)
			{
				stateName = "run";
				string text4 = findDirectionAnim();
				anim.Play(text4);
				state = 1;
			}
			else if (spd >= movement.maxSpd - 1f)
			{
				stateName = "dash";
				string text5 = findDirectionAnim();
				anim.Play(text5);
				state = 3;
			}
		}
		else
		{
			string text6 = findDirectionAnim();
			anim.Play(text6);
			state = 2;
			stateName = "ball";
		}
	}

	private void delayedBallAnim()
	{
		string text = findDirectionAnim();
		anim.Play(text);
		state = 2;
		stateName = "ball";
	}

	private void setAnimatorVar()
	{
	}

	private void initList()
	{
		Vector3 forward = Vector3.forward;
		Vector3 right = Vector3.right;
		Vector3 vector = forward + right;
		Vector3 vector2 = -forward + right;
		dirs.Add(forward);
		dirs.Add(right);
		dirs.Add(-right);
		dirs.Add(-forward);
		dirs.Add(vector);
		dirs.Add(-vector);
		dirs.Add(-vector2);
		dirs.Add(vector2);
	}

	private void setVariables()
	{
		Vector3 to = movePrev;
		float num = 10000f;
		for (int i = 0; i < dirs.Count; i++)
		{
			float num2 = Vector3.Angle(dirs[i], to);
			if (num2 < num)
			{
				num = num2;
				dir = dirs[i];
			}
		}
		for (int j = 0; j < dirs.Count; j++)
		{
			if (dir == dirs[j])
			{
				moveDirState = j;
			}
		}
	}

	public string findDirectionAnim()
	{
		string text = stateName;
		switch (moveDirState)
		{
		case 0:
			text += "Back";
			break;
		case 1:
			text += "Right";
			break;
		case 2:
			text += "Right";
			break;
		case 3:
			text += "Forward";
			break;
		case 4:
			text += "BackRight";
			break;
		case 5:
			text += "ForwardRight";
			break;
		case 6:
			text += "BackRight";
			break;
		case 7:
			text += "ForwardRight";
			break;
		}
		return text;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(base.transform.position, base.transform.position + dir);
	}

	public void PlayDeathAnimation(int deathIndex)
	{
		stop = true;
		switch (deathIndex)
		{
		case 0:
			anim.Play("deathRegular");
			break;
		case 1:
			isSinking = true;
			anim.Play("deathSinkWaterForward");
			break;
		case 2:
			anim.Play("deathFreeze");
			break;
		}
	}

	public void playWinAnimation()
	{
		stop = true;
		anim.Play("win");
	}
}
