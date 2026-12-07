using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PPhysics : MonoBehaviour
{
	private PUI ui;

	private PInputs inputs;

	private PAnimations anim;

	private Rigidbody rb;

	private PlayerSounds aud;

	private LevelManager levelManager;

	public LayerMask groundMask;

	public Transform playerParent;

	public Transform dummyRotation;

	public Transform droppedRing;

	public Transform playerSprite;

	private GameObject groundObj;

	private List<int> angleList = new List<int> { 0, 45, 90, 33, 34, 23, 26, 135, 180 };

	[Space]
	[Header("Modifiable Variables")]
	[Space]
	public float accel;

	public float decel;

	public float grav;

	public float maxSpd;

	public float jmpSpd;

	public float sphereRad;

	public float sphereDist;

	public float turnDecelDiv;

	public float rotSlopeDist;

	public float hurtTime;

	public float spinChargeAcc;

	public float spinChargeMax;

	[Space]
	[Header("Observable Variables")]
	[Space]
	public float spd;

	public float ySpd;

	public float angle;

	public float rollDecel;

	public float spinChargeAmt;

	public Vector3 velocity;

	public Vector3 move;

	public Vector3 moveDir;

	public Vector3 forwardDir;

	public Vector3 groundNormal;

	public Vector3 conservedAirVelocity;

	private Vector3 airVelocity;

	private Vector3 upDir;

	private Vector3 forward;

	private Vector3 yVelocity;

	public int jumpCount;

	public bool freezeInputs;

	public bool freezePlayer;

	public bool freezePlayerXZ;

	public bool ground;

	private bool jump;

	private bool releaseJump;

	private bool isJump;

	private bool rotateAfterLanding;

	public bool spinCharging;

	public bool isRolling;

	public bool isHurt;

	private bool isDead;

	private bool isSkid;

	private string groundTag;

	private void Start()
	{
		setReferences();
	}

	private void setReferences()
	{
		playerParent = base.transform.parent;
		rb = GetComponent<Rigidbody>();
		inputs = GetComponent<PInputs>();
		aud = GetComponent<PlayerSounds>();
		ui = GetComponent<PUI>();
		anim = playerSprite.GetComponent<PAnimations>();
		levelManager = GameObject.FindGameObjectWithTag("LevelManager").GetComponent<LevelManager>();
		base.transform.position = GameObject.FindGameObjectWithTag("PlayerStart").transform.position;
	}

	private void Update()
	{
		updateLoop();
	}

	private void updateLoop()
	{
		setObservableVariables();
		hitWall();
		findGround();
		groundPlayerPhysics();
		checkInputVelocityFreeze();
	}

	private void checkInputVelocityFreeze()
	{
		if (!freezeInputs)
		{
			manageInputs();
		}
		else
		{
			moveDir = Vector3.zero;
		}
		if (freezePlayer)
		{
			setVelocity(Vector3.zero);
		}
		if (freezePlayerXZ)
		{
			setVelocity(new Vector3(0f, rb.velocity.y, 0f));
		}
	}

	private void setObservableVariables()
	{
		forward = dummyRotation.transform.forward;
		if (!ground)
		{
			conservedAirVelocity = rb.velocity;
		}
		else
		{
			jumpCount = 0;
		}
		if (spd < 3f)
		{
			isRolling = false;
		}
		if (isRolling)
		{
			rollDecel = 0.25f;
			spd = Mathf.Lerp(spd, 0f, 0.48000002f * Time.deltaTime);
		}
		else
		{
			rollDecel = 1f;
		}
		if (spinCharging)
		{
			spinChargeAmt = Mathf.Lerp(spinChargeAmt, spinChargeMax, spinChargeAcc * 60f * Time.deltaTime);
		}
		else
		{
			spinChargeAmt = 0f;
		}
	}

	private void groundPlayerPhysics()
	{
		momentum();
		if (ground)
		{
			if (moveDir != Vector3.zero)
			{
				float num = Vector3.Angle(dummyRotation.transform.forward, moveDir);
				if (!spinCharging)
				{
					if (spd < maxSpd)
					{
						spd += accel * 60f * Time.deltaTime;
					}
				}
				else
				{
					spd = Mathf.Lerp(spd, 0f, decel * 120f * Time.deltaTime);
				}
				if (angle < 0.1f)
				{
					spd -= Mathf.Clamp(num, 0f, spd) / turnDecelDiv * 60f * Time.deltaTime;
				}
				if (num < 160f)
				{
					dummyRotation.transform.rotation = Quaternion.RotateTowards(dummyRotation.transform.rotation, Quaternion.LookRotation(moveDir), 10000f / spd * Time.deltaTime);
				}
				else
				{
					spd = 0f;
					dummyRotation.transform.forward = moveDir;
				}
			}
			else
			{
				spd = Mathf.Lerp(spd, 0f, decel * rollDecel * 60f * Time.deltaTime);
			}
			if (returnAngle(angle))
			{
				dummyRotation.transform.rotation = Quaternion.FromToRotation(dummyRotation.transform.up, groundNormal) * dummyRotation.transform.rotation;
			}
		}
		spd = Mathf.Clamp(spd, -5f, maxSpd * 24f);
	}

	private void checkSkid()
	{
	}

	private void manageInputs()
	{
		move = inputs.returnMoveDir();
		convertMoveToMoveDir();
	}

	private void convertMoveToMoveDir()
	{
		moveDir = inputs.returnMoveDir();
		Vector3 vector = new Vector3(groundNormal.y, 0f - groundNormal.x, 0f);
		if (vector == Vector3.zero)
		{
			vector = new Vector3(1f, 0f, 0f);
		}
		Vector3 vector2 = Vector3.forward;
		vector.Normalize();
		vector2.Normalize();
		Vector3 vector3 = vector * moveDir.x + vector2 * moveDir.z;
		vector3.Normalize();
		moveDir = vector3;
	}

	private void findGround()
	{
		Vector3 direction = -upDir;
		if (angle < 50f)
		{
			direction = Vector3.down;
		}
		if (Physics.Raycast(base.transform.position, dummyRotation.forward, out var _, rotSlopeDist, groundMask))
		{
			Debug.Log("Hit forward!");
			direction = -upDir;
		}
		if (Physics.SphereCast(base.transform.position, sphereRad, direction, out var hitInfo2, sphereDist, groundMask))
		{
			Vector3 normal = hitInfo2.normal;
			float ang = Vector3.Angle(Vector3.up, normal);
			if (conservedAirVelocity.y <= 0f && returnAngle(ang) && hitInfo2.distance < 0.9f)
			{
				groundObj = hitInfo2.transform.gameObject;
				string text = hitInfo2.transform.tag;
				groundNormal = normal;
				if (text == "MovingPlatform" && groundTag != "MovingPlatform")
				{
					groundObj.GetComponent<GreenPlatform>().activate();
				}
				groundTag = text;
				if (!ground)
				{
					foundGround();
				}
			}
		}
		else
		{
			groundNormal = Vector3.up;
			if (ground)
			{
				rb.velocity = airVelocity;
				spd = 0f;
			}
			ground = false;
		}
		upDir = groundNormal;
		angle = Vector3.Angle(Vector3.up, upDir);
		base.transform.up = upDir;
		if (ground)
		{
			ySpd = 0f;
		}
		else
		{
			ySpd -= grav * 60f * Time.deltaTime;
		}
		Debug.Log("angle: " + angle);
	}

	private void hitWall()
	{
		float maxDistance = 0.5f;
		bool num = Physics.Raycast(base.transform.position, forward, maxDistance, groundMask);
		bool flag = Physics.Raycast(base.transform.position - base.transform.up / 1.5f, forward, maxDistance, groundMask);
		if (num & flag)
		{
			Debug.Log("Hit Wall!");
			spd = 0f;
		}
	}

	private void foundGround()
	{
		ground = true;
		isJump = false;
		spd = new Vector3(conservedAirVelocity.x, 0f, conservedAirVelocity.z).magnitude;
		rotateAfterLanding = true;
	}

	public void setJump(bool set)
	{
		if (!freezeInputs)
		{
			jump = set;
			jumpCount++;
		}
	}

	public void setSpinCharge(bool set)
	{
		if (!freezeInputs)
		{
			if (set)
			{
				playSound("spinCharge");
			}
			spinCharging = set;
		}
	}

	public void setReleaseJump(bool set)
	{
		if (!freezeInputs)
		{
			releaseJump = set;
		}
	}

	public bool returnSpinCharge()
	{
		return spinCharging;
	}

	public void actSpinDash()
	{
		if (ground)
		{
			spd = spinChargeAmt;
			isRolling = true;
			playSound("spinDash");
		}
	}

	private bool checkJump()
	{
		if (jump)
		{
			ground = false;
			rb.velocity += upDir * jmpSpd * 60f * Time.deltaTime;
			jump = false;
			return true;
		}
		return false;
	}

	private void actJump()
	{
		if (!ground)
		{
			rb.velocity = new Vector3(rb.velocity.x, jmpSpd, rb.velocity.z);
		}
		else
		{
			rb.velocity += upDir * jmpSpd * 60f * Time.deltaTime;
		}
		ground = false;
		jump = false;
		isJump = true;
		isRolling = false;
		spinCharging = false;
		playSound("jump");
	}

	private void actReleaseJump()
	{
		rb.velocity -= upDir * jmpSpd / 2f * 60f * Time.deltaTime;
		releaseJump = false;
	}

	private void FixedUpdate()
	{
		rbMovement();
		checkInputVelocityFreeze();
	}

	private void rbMovement()
	{
		if (jump)
		{
			actJump();
		}
		if (releaseJump)
		{
			actReleaseJump();
		}
		if (ground)
		{
			Vector3 vector = -upDir;
			if (groundNormal == Vector3.up)
			{
				vector = Vector3.zero;
			}
			if (rotateAfterLanding)
			{
				dummyRotation.forward = conservedAirVelocity;
				rotateAfterLanding = false;
				Debug.Log("rotated after landing!!!");
			}
			velocity = dummyRotation.forward * spd + vector * 2f;
			airVelocity = velocity;
			rb.velocity = velocity * 60f * Time.deltaTime;
		}
		else
		{
			if (new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude < maxSpd || Vector3.Angle(rb.velocity, move) > 20f)
			{
				rb.velocity += move * 0.325f * 60f * Time.deltaTime;
			}
			rb.velocity += Vector3.down * grav * 60f * Time.deltaTime;
		}
	}

	public bool returnAngle(float ang)
	{
		int num = Mathf.FloorToInt(ang);
		bool result = false;
		List<int> list = angleList;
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

	private void playSound(string sound)
	{
		aud.playSound(sound);
	}

	private void setVelocity(Vector3 vel)
	{
		rb.velocity = vel;
	}

	public void skid()
	{
		isSkid = true;
		freezeInputs = true;
	}

	public void unfreezeInputs()
	{
		freezeInputs = false;
	}

	private void momentum()
	{
		if (angle > 80f && spd < 0.5f)
		{
			base.transform.up = Vector3.up;
		}
	}

	public void takeDamage()
	{
		int num = ui.returnRingCount();
		if (!isHurt)
		{
			if (num > 0)
			{
				dropRings();
			}
			else
			{
				die();
			}
			isHurt = true;
			StartCoroutine(toggleHurtTime(hurtTime));
		}
	}

	public void dropRings()
	{
		int num = 8;
		int num2 = ui.returnRingCount();
		if (num2 < 8)
		{
			num = num2;
		}
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = new Vector3(Random.Range(-1f, 1f), Random.Range(2f, 5f), Random.Range(-1f, 1f));
			Object.Instantiate(droppedRing, base.transform.position, droppedRing.transform.rotation, null).GetComponent<Rigidbody>().velocity += vector;
		}
		ui.setRingCount(0);
		bounceUp(15f);
		playSound("loseRings");
	}

	public void die()
	{
		if (!isDead)
		{
			freezeInputs = true;
			anim.PlayDeathAnimation(0);
			playSound("die");
			isDead = true;
		}
	}

	public IEnumerator toggleHurtTime(float time)
	{
		yield return new WaitForSeconds(time);
		isHurt = false;
	}

	private void addVelocity()
	{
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

	public void winState()
	{
		freezePlayerXZ = true;
		freezeInputs = true;
		anim.playWinAnimation();
	}

	public float returnVelocityMagnitude()
	{
		return rb.velocity.magnitude;
	}

	public Vector3 returnVelocity()
	{
		return rb.velocity;
	}

	public bool returnGround()
	{
		return ground;
	}

	public bool returnJump()
	{
		return isJump;
	}

	public bool returnRoll()
	{
		return isRolling;
	}

	public bool returnDead()
	{
		return isDead;
	}

	public GameObject returnGroundObj()
	{
		return groundObj;
	}

	public string returnGroundTag()
	{
		return groundTag;
	}
}
