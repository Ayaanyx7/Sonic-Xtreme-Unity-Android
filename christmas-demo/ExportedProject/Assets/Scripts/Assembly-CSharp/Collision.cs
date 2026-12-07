using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Collision : MonoBehaviour
{
	private Inputs plrInp;

	private Animations plrAnim;

	public Transform playerSprite;

	private Animator anim;

	private ParticleManager pM;

	private PlayerSounds snd;

	private UIManager ui;

	private Movement move;

	private Rigidbody rb;

	public bool canGetPath;

	public AudioClip s_getRing;

	public AudioClip s_enemyPop;

	public AudioClip s_enemyHit;

	public AudioClip s_getHat;

	public AudioClip s_win;

	public AudioClip s_scoreCollect;

	public AudioClip s_liveCollect;

	private void Start()
	{
		plrInp = GetComponent<Inputs>();
		move = GetComponent<Movement>();
		plrAnim = playerSprite.GetComponent<Animations>();
		anim = playerSprite.GetComponent<Animator>();
		rb = GetComponent<Rigidbody>();
		ui = GetComponent<UIManager>();
		snd = GetComponent<PlayerSounds>();
		pM = GetComponent<ParticleManager>();
		canGetPath = true;
	}

	private void initVars()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Ring"))
		{
			other.transform.gameObject.AddComponent<RingCollect>();
			ui.ringCount++;
			pM.ringTrigger();
			snd.playOtherSound(s_getRing, 0.25f);
		}
		else if (other.CompareTag("Hat"))
		{
			other.transform.gameObject.AddComponent<HatCollect>();
			ui.hatCount++;
			pM.ringTrigger();
			snd.playOtherSound(s_getHat, 1f);
		}
		else if (other.CompareTag("Bounce"))
		{
			bounce(other.gameObject);
		}
		else if (other.CompareTag("Sink"))
		{
			base.transform.position = other.gameObject.GetComponent<Collider>().ClosestPointOnBounds(base.transform.position) + Vector3.down * 0.05f;
			move.freezeInPlace = true;
			move.Die(1);
		}
		else if (other.CompareTag("PathNode"))
		{
			if (!move.followingPath && canGetPath)
			{
				move.followingPath = true;
				getSetPathInfo(other.gameObject);
				move.setVelocity(Vector3.zero);
				snd.playSound("roll");
			}
		}
		else if (other.CompareTag("Hurt"))
		{
			if (!move.hurtToggle)
			{
				move.getHurt();
			}
		}
		else if (other.CompareTag("Die"))
		{
			if (!move.isDead)
			{
				move.Die(0);
			}
		}
		else if (other.CompareTag("1Up"))
		{
			move.invincible = true;
			Object.Destroy(other.gameObject);
			snd.playOtherSound(s_liveCollect, 1f);
		}
		else if (other.CompareTag("50Score"))
		{
			other.GetComponent<ScoreCollect>().collect();
			snd.playOtherSound(s_scoreCollect, 1f);
		}
		else if (other.CompareTag("Spring"))
		{
			SpringInfo component = other.GetComponent<SpringInfo>();
			springAction(component.goingUp, component.springSpd, other.transform.up);
			component.activateSpring();
			snd.playOtherSound(component.clip, 0.5f);
		}
		else if (other.CompareTag("Enemy"))
		{
			if (move.isJump || move.isRoll || move.spinDash || move.invincible)
			{
				Enemy component2 = other.GetComponent<Enemy>();
				StartCoroutine(pM.startEnemySmoke(0.1f));
				snd.playOtherSound(s_enemyHit, 0.5f);
				if (move.isJump)
				{
					move.ground = false;
					component2.hitEnemy();
					if (component2.accurateBounce)
					{
						move.bounceAccurate(25f, Vector3.zero, component2.transform.position);
					}
					else
					{
						move.bounceUp(25f);
					}
				}
			}
			else if (!move.hurtToggle)
			{
				move.getHurt();
			}
		}
		else if (other.CompareTag("Enemy2"))
		{
			if (move.isJump || move.isRoll || move.spinDash || move.invincible)
			{
				StartCoroutine(pM.startEnemySmoke(0.1f));
				snd.playOtherSound(s_enemyHit, 0.5f);
				if (move.isJump)
				{
					move.ground = false;
					move.setVelocity(new Vector3(rb.velocity.x, 20f, rb.velocity.z));
				}
			}
			else
			{
				move.getHurt();
			}
		}
		else if (other.CompareTag("Win"))
		{
			switch (SceneManager.GetActiveScene().buildIndex)
			{
			case 2:
				PlayerPrefs.SetInt("JG_COMPLETE", 1);
				break;
			case 3:
				PlayerPrefs.SetInt("CF_COMPLETE", 1);
				break;
			case 4:
				PlayerPrefs.SetInt("RS_COMPLETE", 1);
				break;
			case 5:
				PlayerPrefs.SetInt("DE_COMPLETE", 1);
				break;
			}
			winLevel();
		}
		else if (other.CompareTag("Win2"))
		{
			winLevel2();
		}
		else
		{
			other.CompareTag("Present");
		}
	}

	public void winLevel()
	{
		move.enabled = false;
		plrAnim.enabled = false;
		move.setVelocity(new Vector3(0f, rb.velocity.y, 0f));
		anim.speed = 1f;
		anim.Play("win");
		bool credits = checkIfLevelsAllCompleted();
		StartCoroutine(fadeOut(4f, credits));
		GameObject.FindGameObjectWithTag("LevelManager").GetComponent<AudioSource>().Stop();
		snd.playOtherSound(s_win, 1f);
	}

	private void winLevel2()
	{
		move.enabled = false;
		plrAnim.enabled = false;
		move.setVelocity(new Vector3(0f, rb.velocity.y, 0f));
		anim.speed = 1f;
		anim.Play("win");
		GameObject.FindGameObjectWithTag("LevelManager").GetComponent<AudioSource>().Stop();
		snd.playOtherSound(s_win, 1f);
	}

	private bool checkIfLevelsAllCompleted()
	{
		int num = PlayerPrefs.GetInt("JG_COMPLETE");
		int num2 = PlayerPrefs.GetInt("CF_COMPLETE");
		int num3 = PlayerPrefs.GetInt("RS_COMPLETE");
		int num4 = PlayerPrefs.GetInt("DE_COMPLETE");
		Debug.Log("jg: " + num);
		Debug.Log("cf: " + num2);
		Debug.Log("rs: " + num3);
		Debug.Log("de: " + num4);
		if (num == 1 && num2 == 1 && num3 == 1 && num4 == 1)
		{
			return true;
		}
		return false;
	}

	private IEnumerator fadeOut(float sec, bool credits)
	{
		yield return new WaitForSeconds(sec);
		GameObject gameObject = GameObject.FindGameObjectWithTag("LevelManager");
		if (!credits || PlayerPrefs.GetInt("SeenCredits") == 1)
		{
			gameObject.GetComponent<LevelManager>().fadeOut(1);
			yield break;
		}
		gameObject.GetComponent<LevelManager>().fadeOut(6);
		PlayerPrefs.SetInt("SeenCredits", 1);
	}

	private void springAction(bool up, float force, Vector3 dir)
	{
		base.transform.position += dir * 60f * Time.deltaTime;
		if (up)
		{
			move.ground = false;
			rb.velocity = Vector3.up * force * 60f * Time.deltaTime;
		}
		else
		{
			base.transform.forward = dir;
			move.spd = force * 60f * Time.deltaTime;
			move.moveDir = base.transform.forward;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("GoUp"))
		{
			float liftSpeed = other.GetComponent<LiftUp>().liftSpeed;
			goUp(liftSpeed);
		}
		else if (other.CompareTag("Bounce"))
		{
			float amt = other.GetComponent<Bounce>().BounceSpeed / 2f;
			goUp(amt);
		}
		else if (other.CompareTag("Hurt"))
		{
			if (!move.hurtToggle)
			{
				move.getHurt();
			}
		}
		else if (other.CompareTag("CrushBottom") && move.ground && !move.isDead)
		{
			move.Die(0);
		}
	}

	public void OnCollisionEnter(UnityEngine.Collision collision)
	{
		if (collision.transform.CompareTag("Button"))
		{
			Button component = collision.transform.GetComponent<Button>();
			if (!component.pushed)
			{
				component.pushed = true;
				component.Activate();
			}
		}
	}

	private void goUp(float amt)
	{
		move.ground = false;
		rb.velocity += Vector3.up * amt * 50f * Time.deltaTime;
	}

	private void bounce(GameObject other)
	{
		Bounce component = other.GetComponent<Bounce>();
		float bounceSpeed = component.BounceSpeed;
		rb.velocity = new Vector3(rb.velocity.x, bounceSpeed, rb.velocity.z);
		component.triggerEvent();
	}

	private void checkBasicTriggerCollisions()
	{
	}

	private void getSetPathInfo(GameObject other)
	{
		PathInfo component = other.transform.parent.GetComponent<PathInfo>();
		move.nodes = component.nodes;
		move.PathIndex = 1;
		move.pathSpd = component.pathSpd;
		move.pathManagerObj = component.pathManager;
		move.pathEndsAir = component.endAir;
		move.addStarPath = component.starParticles;
		move.pathTurnOffAfter = component.turnOffAfter;
	}

	public IEnumerator canGetPathToggle()
	{
		yield return new WaitForSeconds(0.5f);
		canGetPath = true;
	}
}
