using System.Collections.Generic;
using UnityEngine;

public class Animations : MonoBehaviour
{
	private SpriteRenderer rend;

	private Movement movement;

	private GameObject player;

	public GameObject dumPlayer;

	private Animator anim;

	private Vector3 dir;

	private Vector3 movePrev;

	public int moveDirState;

	public int state;

	public List<Vector3> dirs;

	public bool xFlip;

	public string stateName;

	private bool isSinking;

	private void Start()
	{
		rend = GetComponent<SpriteRenderer>();
		player = GameObject.FindGameObjectWithTag("Player");
		movement = player.GetComponent<Movement>();
		anim = GetComponent<Animator>();
		initList();
	}

	private void Update()
	{
		if (!movement.isDead)
		{
			if (movement.move != Vector3.zero && !movement.isSkid)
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
			if (isSinking)
			{
				player.transform.position += Vector3.down * 0.005f * 60f * Time.deltaTime;
			}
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
			anim.speed = Mathf.Clamp(movement.spd / 13f, 0.118f, 0.95f);
		}
		else if (stateName == "spinDash")
		{
			anim.speed = Mathf.Clamp(movement.curSpinDashPower / 30f, 0.1f, 1f);
		}
		else if (stateName == "ball")
		{
			anim.speed = Mathf.Clamp(movement.realVelocity / 1.2f, 0.15f, 1.2f);
		}
		else
		{
			anim.speed = 1f;
		}
	}

	private void setAnimations()
	{
		float spd = movement.spd;
		if (movement.ground)
		{
			if (movement.spinDash)
			{
				stateName = "spinDash";
				string text = findDirectionAnim();
				anim.Play(text);
				state = 2;
			}
			else if (movement.isRoll)
			{
				stateName = "ball";
				string text2 = findDirectionAnim();
				anim.Play(text2);
				state = 2;
			}
			else if (movement.isSkid)
			{
				string text3 = findDirectionAnim();
				anim.Play(text3);
				state = 4;
				stateName = "skid";
			}
			else if (spd < 0.5f)
			{
				string text4 = findDirectionAnim();
				anim.Play(text4);
				state = 0;
				stateName = "idle";
			}
			else if (spd >= 0.5f && spd < movement.maxSpd - 1f)
			{
				string text5 = findDirectionAnim();
				anim.Play(text5);
				state = 1;
				stateName = "run";
			}
			else if (spd >= movement.maxSpd - 1f)
			{
				string text6 = findDirectionAnim();
				anim.Play(text6);
				state = 3;
				stateName = "dash";
			}
		}
		else
		{
			string text7 = findDirectionAnim();
			anim.Play(text7);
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
}
