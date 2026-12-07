using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
	private Inputs inp;

	private Collider coll;

	private Collision colls;

	private Animations anim;

	private PlayerSounds snd;

	private Rigidbody rb;

	private Transform playerParent;

	private UIManager ui;

	[Space]
	[Header("Modifiable Variables")]
	[Space]
	public GameObject droppedRing;

	public GameObject playerSprite;

	private CreateDropShadow shadow;

	public LayerMask mask;

	public float rad;

	public float rollRad;

	public float dist;

	public float grav;

	public float acc;

	public float decel;

	public float maxSpd;

	private float realMaxSpd;

	public float jmpSpd;

	public float skidThreshold;

	public float airAccel;

	public float rollFric;

	public float rollCancelSpd;

	public float instantTurnSpd;

	public float maxSpinDashPower;

	public float spinDashPower;

	public float turnSpd;

	public float rollAcc;

	public float rollMaxSpd;

	public bool accelerateRoll;

	[Space]
	[Header("Observable Variables")]
	[Space]
	public float hor;

	public float ver;

	public float curSpinDashPower;

	public bool ground;

	public bool isRoll;

	public bool doubleJmp;

	public bool doubleJmpToggle;

	public bool releaseJmp;

	public bool releaseJmpToggle;

	public bool isSkid;

	public float yVelocity;

	public float spd;

	public float groundAngle;

	public float yVelocityRetained;

	public Vector3 move;

	private Vector3 realDir;

	public Vector3 moveDir;

	private Vector3 velocity;

	public Vector3 groundNormal;

	private Vector3 airVelocity;

	private Vector3 slopeDir;

	public Vector3 visualUpDir;

	private Vector3 groundPos;

	private Vector3 savedAirVelocity;

	private Vector3 realScale;

	public string groundTag;

	public bool isJump;

	private bool jumpButtonToggle;

	private bool jmp;

	public bool spinDash;

	private bool canInputActions;

	public bool isDead;

	public bool gravityEnabled;

	public bool freezeInPlace;

	private bool onPlatform;

	private float topHeight;

	public bool canFall;

	public float realVelocity;

	public bool hurtToggle;

	public bool invincible;

	private float invincTimer;

	public bool canRollAccelerate;

	public Transform pathManagerObj;

	public float pathSpd;

	public bool followingPath;

	public int PathIndex;

	public Vector3 pathDir;

	public List<Transform> nodes;

	public bool pathTurnOffAfter;

	public bool pathEndsAir;

	public bool addStarPath;

	public Transform curNode;

	public Transform nodeParent;

	private bool extraMove;

	private Vector3 extraMoveDir;

	private float extraSpd;

	private bool setToAirSpd;

	public Transform movingPlatform;

	public float visRayRad;

	public float visRayDist;

	private void Start()
	{
		Physics.IgnoreLayerCollision(0, 10, ignore: false);
		canInputActions = true;
		gravityEnabled = true;
		getReferences();
	}

	private void getReferences()
	{
		rb = GetComponent<Rigidbody>();
		snd = GetComponent<PlayerSounds>();
		shadow = playerSprite.GetComponent<CreateDropShadow>();
		anim = playerSprite.GetComponent<Animations>();
		playerParent = base.transform.root;
		colls = GetComponent<Collision>();
		coll = GetComponent<Collider>();
		ui = GetComponent<UIManager>();
		inp = GetComponent<Inputs>();
		realMaxSpd = maxSpd;
		realScale = base.transform.localScale;
	}

	private void Update()
	{
		if (followingPath)
		{
			followPathLogic();
		}
		else if (!isDead)
		{
			coll.enabled = true;
			conditions();
			checkGround();
			getGround();
			inputs();
			addSpeed();
			addGravity();
			hitWall();
			momentum();
			setRotation();
			bigAssStupidGroundRaycastToSimulateOld();
		}
		if (base.transform.localScale != realScale)
		{
			base.transform.localScale = realScale;
		}
	}

	private void inputs()
	{
		move = inp.getMoveDir();
		Vector3 vector = new Vector3(groundNormal.y, 0f - groundNormal.x, 0f);
		if (vector == Vector3.zero)
		{
			vector = new Vector3(1f, 0f, 0f);
		}
		Vector3 forward = Vector3.forward;
		vector.Normalize();
		forward.Normalize();
		realDir = vector * move.x + forward * move.z;
		realDir.Normalize();
		moveDir = realDir;
		realMaxSpd = maxSpd;
	}

	private void actionInputs()
	{
		if (!canInputActions)
		{
			return;
		}
		if (Input.GetAxis("Jump") != 0f && !spinDash)
		{
			if (!jumpButtonToggle)
			{
				if (ground && !jmp)
				{
					jmp = true;
					snd.playSound("jump");
				}
				else if (!ground && !doubleJmpToggle)
				{
					releaseJmpToggle = true;
					jmp = true;
					doubleJmpToggle = true;
					snd.playSound("jump2");
				}
			}
			jumpButtonToggle = true;
		}
		else
		{
			jumpButtonToggle = false;
		}
		if (Input.GetAxis("Jump") == 0f && isJump && yVelocityRetained > jmpSpd / 2f && !releaseJmpToggle)
		{
			releaseJmp = true;
		}
		if (Input.GetAxis("Spindash") != 0f && ground && spd < 7f && !spinDash)
		{
			spinDash = true;
			snd.playSound("spinCharge");
		}
		if (Input.GetAxis("Spindash") == 0f && spinDash)
		{
			spd = curSpinDashPower;
			spinDash = false;
			isRoll = true;
			snd.playSound("spinDash");
		}
		if (Input.GetAxis("Roll") != 0f && !isRoll && spd > 0.1f && ground)
		{
			isRoll = true;
		}
	}

	private void momentum()
	{
		if (!isSkid)
		{
			etendosStupidMomentum();
		}
		if (groundAngle > 80f && spd < 0.5f)
		{
			groundNormal = Vector3.up;
		}
	}

	private void conditions()
	{
		realVelocity = rb.velocity.magnitude;
		if (ground)
		{
			groundAngle = Vector3.Angle(Vector3.up, groundNormal);
			if (spd < rollCancelSpd)
			{
				isRoll = false;
			}
			Vector3 lhs = Vector3.Cross(Vector3.up, groundNormal);
			slopeDir = Vector3.Cross(lhs, groundNormal);
		}
		else
		{
			spinDash = false;
			canRollAccelerate = false;
			isRoll = false;
		}
		if (spinDash)
		{
			curSpinDashPower += spinDashPower * 60f * Time.deltaTime;
			curSpinDashPower = Mathf.Clamp(curSpinDashPower, 0f, maxSpinDashPower);
			isRoll = false;
		}
		else
		{
			curSpinDashPower = 0f;
		}
		if (!ground)
		{
			yVelocityRetained = rb.velocity.y;
			topHeight = base.transform.position.y;
		}
		else
		{
			groundPos = base.transform.position;
			topHeight = base.transform.position.y;
		}
		if (movingPlatform != null)
		{
			base.transform.parent = movingPlatform.transform;
		}
		else
		{
			base.transform.parent = playerParent.transform;
		}
		if (invincible)
		{
			if (invincTimer < 800f)
			{
				invincTimer += 60f * Time.deltaTime;
				return;
			}
			invincible = false;
			invincTimer = 0f;
		}
	}

	private void setRotation()
	{
		float num = Vector3.Angle(base.transform.forward, moveDir);
		if (move != Vector3.zero && !isSkid && ground)
		{
			if (num > skidThreshold && spd > instantTurnSpd)
			{
				if (isRoll)
				{
					spd = Mathf.Lerp(spd, 0f, decel * rollAcc * 10f * num / 8f * Time.deltaTime);
				}
				else
				{
					isSkid = true;
					canInputActions = false;
					snd.playSound("skid");
				}
			}
			else if (spd <= instantTurnSpd)
			{
				base.transform.rotation = Quaternion.LookRotation(moveDir);
			}
			else
			{
				if (groundAngle < 5f)
				{
					spd -= Quaternion.Angle(base.transform.rotation, Quaternion.LookRotation(moveDir)) * 0.01f * 60f * Time.deltaTime;
				}
				base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, Quaternion.LookRotation(moveDir), turnSpd / (spd / 5f) * Time.deltaTime);
			}
		}
		if (returnAngle() || groundTag == "SmoothPath")
		{
			base.transform.rotation = Quaternion.FromToRotation(base.transform.up, groundNormal) * base.transform.rotation;
		}
		else
		{
			base.transform.rotation = Quaternion.FromToRotation(base.transform.up, Vector3.up) * base.transform.rotation;
		}
	}

	private void addSpeed()
	{
		if (spinDash)
		{
			spd = Mathf.Lerp(spd, 0f, 30f * Time.deltaTime);
			return;
		}
		if (isSkid)
		{
			spd = Mathf.Lerp(spd, 0f, decel * 90f * Time.deltaTime);
			if (spd < 0.1f)
			{
				isSkid = false;
				canInputActions = true;
			}
			return;
		}
		int num = 2;
		float num2 = realMaxSpd;
		if (isRoll)
		{
			num2 *= rollMaxSpd;
		}
		if (spd > realMaxSpd)
		{
			spd = Mathf.Lerp(spd, num2, 6f * Time.deltaTime);
		}
		if (move != Vector3.zero)
		{
			num = ((!isRoll) ? 2 : 0);
			float num3 = acc;
			if (isRoll && accelerateRoll && canRollAccelerate)
			{
				num3 = acc * rollAcc;
			}
			if ((accelerateRoll && canRollAccelerate) || !isRoll)
			{
				spd += num3 * 60f * Time.deltaTime;
			}
			else
			{
				spd = Mathf.Lerp(spd, 0f, rollFric * 40f * Time.deltaTime);
			}
		}
		else
		{
			num = 0;
			if (!isRoll)
			{
				spd = Mathf.Lerp(spd, 0f, decel * 60f * Time.deltaTime);
				num = 0;
			}
			else if (groundAngle < 2f)
			{
				spd = Mathf.Lerp(spd, 0f, decel * 40f * Time.deltaTime);
			}
		}
		spd = Mathf.Clamp(spd, num, realMaxSpd + 50f);
	}

	private void checkGround()
	{
		float maxDistance = 1.4f;
		float num = 1f;
		bool num2 = Physics.Raycast(base.transform.position + base.transform.right / num, -base.transform.up, maxDistance, mask);
		bool flag = Physics.Raycast(base.transform.position + base.transform.forward / num, -base.transform.up, maxDistance, mask);
		bool flag2 = Physics.Raycast(base.transform.position - base.transform.right / num, -base.transform.up, maxDistance, mask);
		bool flag3 = Physics.Raycast(base.transform.position - base.transform.forward / num, -base.transform.up, maxDistance, mask);
		bool flag4 = Physics.Raycast(base.transform.position, -base.transform.up, maxDistance, mask);
		if (!(num2 | flag | flag2 | flag3 | flag4))
		{
			isRoll = false;
		}
	}

	private void checkGroundProperties(GameObject g)
	{
		if (g.transform.CompareTag("MovingPlatform"))
		{
			if (g != movingPlatform)
			{
				WaypointPlatform component = g.GetComponent<WaypointPlatform>();
				if (component != null && !component.playerToggle)
				{
					component.activated = true;
					component.playerToggle = true;
				}
				movingPlatform = g.transform;
			}
		}
		else if (g.transform.CompareTag("Conveyor"))
		{
			ConveyorData component2 = g.GetComponent<ConveyorData>();
			extraMove = true;
			extraMoveDir = component2.getDir();
			extraSpd = component2.spd;
		}
		if (movingPlatform != null && !g.transform.CompareTag("MovingPlatform"))
		{
			if (movingPlatform.GetComponent<WaypointPlatform>() != null)
			{
				getOffPlatform();
			}
			else
			{
				movingPlatform = null;
			}
		}
		if (!g.transform.CompareTag("Conveyor"))
		{
			extraMove = false;
		}
	}

	private void getGround()
	{
		retainAirVelocity();
		float radius = rad;
		if (isRoll && groundAngle < 5f)
		{
			radius = rollRad;
		}
		if (Physics.SphereCast(base.transform.position, radius, -base.transform.up, out var hitInfo, dist + Mathf.Abs(yVelocity * 0.1f / 1.25f), mask))
		{
			GameObject g = hitInfo.transform.gameObject;
			groundTag = hitInfo.transform.tag;
			checkGroundProperties(g);
			if (!(yVelocityRetained <= 0f))
			{
				return;
			}
			groundNormal = hitInfo.normal;
			canFall = false;
			bool flag = true;
			groundAngle = Vector3.Angle(Vector3.up, hitInfo.normal);
			if (!ground)
			{
				land(hitInfo);
				int num = Mathf.RoundToInt(Vector3.Angle(Vector3.up, groundNormal));
				Debug.Log(num);
				if (num == 45 && groundAngle > 10f && yVelocityRetained <= -3f && Vector3.Distance(base.transform.position, groundPos) > 1f)
				{
					float num2 = Mathf.Abs(yVelocityRetained) * 1.01f;
					Vector3 to = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
					flag = false;
					setRotation();
					Vector3 lhs = Vector3.Cross(Vector3.up, groundNormal);
					slopeDir = Vector3.Cross(lhs, groundNormal);
					if (!(Vector3.Angle(slopeDir, to) > 100f) || !(to.magnitude * 2f > to.magnitude + num2))
					{
						base.transform.forward = slopeDir;
						moveDir = slopeDir;
						move = slopeDir;
						Debug.Log("reattach");
						spd = to.magnitude;
						spd += num2 / 2f;
					}
				}
				if (flag)
				{
					Vector3 forward = (moveDir = new Vector3(rb.velocity.x, 0f, rb.velocity.z));
					base.transform.forward = forward;
					spd = forward.magnitude;
				}
			}
			ground = true;
			return;
		}
		if (movingPlatform != null)
		{
			if (movingPlatform.GetComponent<WaypointPlatform>() != null)
			{
				getOffPlatform();
			}
			else
			{
				movingPlatform = null;
			}
		}
		ground = false;
		groundNormal = Vector3.up;
		yVelocityRetained = rb.velocity.y;
	}

	private void getOffPlatform()
	{
		if (movingPlatform != null)
		{
			movingPlatform.GetComponent<WaypointPlatform>().playerToggle = false;
			movingPlatform = null;
		}
	}

	private void retainAirVelocity()
	{
		if (!ground)
		{
			airVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
		}
	}

	private void landWithVelocity()
	{
		Debug.Log("Convert Velocity");
		Vector3 forward = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
		spd = forward.magnitude / 30f;
		moveDir = forward;
		base.transform.forward = forward;
	}

	private void land(RaycastHit hit)
	{
		doubleJmpToggle = false;
		releaseJmpToggle = false;
		isJump = false;
	}

	private void addGravity()
	{
		if (!ground)
		{
			yVelocity -= grav * 60f * Time.deltaTime;
		}
		else
		{
			yVelocity = 0f;
		}
	}

	public void bounceUp(float amt)
	{
		ground = false;
		rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y / 8f, rb.velocity.z);
		rb.velocity += Vector3.up * amt * 60f * Time.deltaTime;
	}

	public void bounceAccurate(float amt, Vector3 direction, Vector3 position)
	{
		ground = false;
		Vector3 normalized = (base.transform.position - position).normalized;
		rb.velocity /= 2f;
		rb.velocity += normalized * amt * 60f * Time.deltaTime;
	}

	private void movePlayer()
	{
		if (ground)
		{
			Vector3 vector = Vector3.up * yVelocity;
			Vector3 vector2 = move * spd;
			velocity = vector;
			base.transform.position += (velocity + vector2) * 60f * Time.deltaTime;
		}
	}

	private void movePlayerRigidbody()
	{
		if (freezeInPlace)
		{
			return;
		}
		if (setToAirSpd)
		{
			rb.velocity = pathDir * pathSpd / 2.5f * 60f * Time.deltaTime;
			setToAirSpd = false;
		}
		if (jmp)
		{
			if (ground)
			{
				ground = false;
				if (groundAngle > 40f)
				{
					rb.velocity += base.transform.up * jmpSpd * 25f;
				}
				else
				{
					rb.velocity += Vector3.up * jmpSpd * 25f;
				}
				jmp = false;
				isJump = true;
			}
			else
			{
				Debug.Log(groundNormal);
				rb.velocity = new Vector3(rb.velocity.x, jmpSpd * 24f, rb.velocity.z);
				jmp = false;
				isJump = true;
			}
		}
		if (ground)
		{
			Vector3 vector = base.transform.forward * spd;
			rb.velocity = vector * 60f * Time.deltaTime;
			if (extraMove)
			{
				base.transform.position += extraMoveDir * extraSpd * Time.deltaTime;
			}
			return;
		}
		if (gravityEnabled)
		{
			rb.velocity += Vector3.down * grav * 1200f * Time.deltaTime;
		}
		else
		{
			rb.velocity = Vector3.zero;
		}
		rb.velocity += moveDir * airAccel * 30f * Time.deltaTime;
		if (releaseJmp)
		{
			float num = 2.75f;
			releaseJmpToggle = true;
			rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y / num, rb.velocity.z);
			releaseJmp = false;
		}
	}

	private void FixedUpdate()
	{
		if (!followingPath)
		{
			movePlayerRigidbody();
			return;
		}
		followPathLogic();
		base.transform.position += pathDir * pathSpd * Time.deltaTime;
	}

	public void setForward(Vector3 forward)
	{
		base.transform.forward = forward;
	}

	private void hitWall()
	{
		float maxDistance = 0.5f;
		bool num = Physics.Raycast(base.transform.position, base.transform.forward, maxDistance, mask);
		bool flag = Physics.Raycast(base.transform.position - base.transform.up / 1.5f, base.transform.forward, maxDistance, mask);
		if (num & flag)
		{
			Debug.Log("Hit Wall!");
			spd = 0f;
			isRoll = false;
		}
	}

	private void hitTopWall()
	{
		float maxDistance = 0.1f;
		if (Physics.Raycast(base.transform.position + base.transform.up, base.transform.up, maxDistance, mask))
		{
			rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(base.transform.position, base.transform.position + slopeDir);
	}

	public void getHurt()
	{
		if (invincible)
		{
			return;
		}
		if (ui.ringCount == 0)
		{
			if (!isDead)
			{
				freezeInPlace = true;
				Die(0);
			}
			return;
		}
		ground = false;
		rb.velocity = new Vector3(rb.velocity.x, 15f, rb.velocity.z);
		hurtToggle = true;
		int num = 8;
		if (ui.ringCount < 8)
		{
			num = ui.ringCount;
		}
		ui.ringCount = 0;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = new Vector3(Random.Range(-1f, 1f), Random.Range(2f, 5f), Random.Range(-1f, 1f));
			Object.Instantiate(droppedRing, base.transform.position, droppedRing.transform.rotation, null).GetComponent<Rigidbody>().velocity += vector;
		}
		snd.playSound("loseRings");
		StartCoroutine(hurtToggleTimer());
	}

	private void etendosStupidMomentum()
	{
		float num = 0.25f;
		float num2 = Vector3.Angle(slopeDir, base.transform.forward);
		if (groundAngle > 10f)
		{
			if (num2 < 20f)
			{
				spd += num * 60f * Time.deltaTime;
			}
			else if (num2 > 120f && !isRoll)
			{
				spd -= num * 25f * 0.5f * groundAngle / 24f * Time.deltaTime;
			}
		}
	}

	private IEnumerator hurtToggleTimer()
	{
		yield return new WaitForSeconds(3f);
		hurtToggle = false;
	}

	public void Die(int deathIndex)
	{
		isDead = true;
		anim.PlayDeathAnimation(deathIndex);
		base.enabled = false;
		rb.velocity = Vector3.zero;
		GameObject.FindGameObjectWithTag("LevelManager").GetComponent<LevelManager>().fadeOut(SceneManager.GetActiveScene().buildIndex);
		GameObject.FindGameObjectWithTag("LevelManager").GetComponent<LevelManager>().next = false;
		snd.playSound("die");
	}

	public void followPathLogic()
	{
		Physics.IgnoreLayerCollision(0, 10, ignore: true);
		isRoll = true;
		canRollAccelerate = false;
		inp.rollHeld = false;
		curNode = nodes[PathIndex];
		pathDir = (curNode.position - base.transform.position).normalized;
		if (PathIndex > nodes.Count - 2)
		{
			followingPath = false;
			colls.canGetPath = false;
			addStarPath = false;
			if (pathEndsAir)
			{
				isRoll = false;
				ground = false;
				moveDir = pathDir;
				base.transform.forward = pathDir;
				move = pathDir;
				setToAirSpd = true;
			}
			else
			{
				moveDir = pathDir;
				base.transform.forward = pathDir;
				move = pathDir;
				spd = pathSpd;
			}
			if (pathManagerObj != null)
			{
				PathManager component = pathManagerObj.GetComponent<PathManager>();
				if (pathTurnOffAfter)
				{
					component.deactivate();
				}
			}
			StartCoroutine(colls.canGetPathToggle());
			Physics.IgnoreLayerCollision(0, 10, ignore: false);
		}
		else
		{
			ground = true;
			float num = 0.4f;
			if (Vector3.Distance(curNode.position, base.transform.position) < num)
			{
				PathIndex++;
			}
		}
	}

	public void setJmp()
	{
		if (ground)
		{
			jmp = true;
			snd.playSound("jump");
		}
		else if (!ground && !doubleJmpToggle)
		{
			releaseJmpToggle = true;
			doubleJmpToggle = true;
			jmp = true;
			snd.playSound("jump2");
		}
	}

	public void setReleaseJmp()
	{
		if (isJump && yVelocityRetained > jmpSpd / 2f && !releaseJmpToggle)
		{
			releaseJmp = true;
		}
	}

	public void setSpindash()
	{
		if (spd < 1f && !spinDash && ground && !isSkid)
		{
			spinDash = true;
			snd.playSound("spinCharge");
		}
	}

	public void releaseSpindash()
	{
		if (spinDash)
		{
			spd = curSpinDashPower;
			spinDash = false;
			isRoll = true;
			snd.playSound("spinDash");
		}
	}

	public void setRoll()
	{
		if (!isRoll && spd > rollCancelSpd + 2f && ground)
		{
			isRoll = true;
			snd.playSound("roll");
		}
	}

	public void setVelocity(Vector3 vel)
	{
		rb.velocity = vel;
	}

	public bool returnAngle()
	{
		int num = Mathf.RoundToInt(groundAngle);
		bool result = false;
		List<int> list = new List<int> { 0, 45, 90, 33, 34, 135, 180 };
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == num)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void addVelocity(Vector3 vel)
	{
	}

	public void bigAssStupidGroundRaycastToSimulateOld()
	{
		visualUpDir = base.transform.up;
		if (!Physics.SphereCast(base.transform.position, visRayRad, -base.transform.up, out var _, visRayDist, mask))
		{
			visualUpDir = Vector3.up;
		}
	}
}
