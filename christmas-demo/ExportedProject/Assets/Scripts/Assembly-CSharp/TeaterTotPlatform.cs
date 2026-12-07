using UnityEngine;

public class TeaterTotPlatform : MonoBehaviour
{
	private GameObject player;

	private PlayerSounds snd;

	public GameObject platform1;

	public GameObject platform2;

	private Vector3 init1;

	private Vector3 init2;

	private Vector3 end1;

	private Vector3 end2;

	public int blockLimit;

	private Vector3 target1;

	private Vector3 target2;

	private Vector3 dir1;

	private Vector3 dir2;

	public bool moving;

	public bool done1;

	public bool done2;

	public bool reset;

	public float spd;

	public int limit;

	public float resetTimer;

	public AudioClip landOn;

	private void Start()
	{
		Invoke("getPlayer", 0.05f);
		platform2.transform.position += Vector3.up * 4f;
		init1 = platform1.transform.position;
		init2 = platform2.transform.position;
		getNewPositions(ye: false);
	}

	private void getPlayer()
	{
		player = GameObject.FindGameObjectWithTag("Player");
		snd = player.GetComponent<PlayerSounds>();
	}

	private void resetPositions()
	{
		if (!moving && !done1 && !done2)
		{
			platform1.transform.position = Vector3.Lerp(platform1.transform.position, init1, 3f * Time.deltaTime);
			platform2.transform.position = Vector3.Lerp(platform2.transform.position, init2, 3f * Time.deltaTime);
		}
	}

	private void Update()
	{
		if (player == null)
		{
			player = GameObject.FindGameObjectWithTag("Player");
		}
		if (checkIfInitPos())
		{
			reset = false;
			resetTimer = 0f;
		}
		if (reset)
		{
			resetPositions();
		}
		if (!moving && !checkIfInitPos())
		{
			resetTimer += 5f * Time.deltaTime;
			if (resetTimer > 30f)
			{
				reset = true;
				resetTimer = 0f;
			}
		}
	}

	private bool checkIfInitPos()
	{
		Vector3 position = platform1.transform.position;
		Vector3 position2 = platform2.transform.position;
		float num = 0.5f;
		if (Vector3.Distance(position, init1) < num && Vector3.Distance(position2, init2) < num)
		{
			return true;
		}
		return false;
	}

	private bool canGoUp()
	{
		GameObject gameObject = platform1;
		Vector3 vector = init1;
		if (platform1.transform.position.y > platform2.transform.position.y)
		{
			gameObject = platform1;
			vector = init1;
		}
		else
		{
			gameObject = platform2;
			vector = init2;
		}
		if (gameObject.transform.position == vector + Vector3.up * blockLimit * 2f)
		{
			return false;
		}
		return true;
	}

	private void movement()
	{
		if (moving)
		{
			if (Vector3.Distance(platform1.transform.position, target1) < 0.2f)
			{
				platform1.transform.position = target1;
				done1 = true;
			}
			else
			{
				platform1.transform.position += dir1 * spd * 60f * Time.deltaTime;
			}
			if (Vector3.Distance(platform2.transform.position, target2) < 0.2f)
			{
				platform2.transform.position = target2;
				done2 = true;
			}
			else
			{
				platform2.transform.position += dir2 * spd * 60f * Time.deltaTime;
			}
			if (done1 && done2)
			{
				moving = false;
			}
			resetTimer = 0f;
		}
		else
		{
			done1 = false;
			done2 = false;
		}
	}

	public void hitTop(GameObject obj)
	{
		if (!moving && !reset && canGoUp())
		{
			GameObject gameObject = obj;
			gameObject = ((!(obj == platform1)) ? platform1 : platform2);
			float num = player.transform.position.y - player.transform.GetComponent<CapsuleCollider>().bounds.size.y / 2f;
			float num2 = obj.transform.position.y + obj.transform.GetComponent<Collider>().bounds.size.y / 2f;
			if (num >= num2 && num2 > gameObject.transform.position.y)
			{
				Debug.Log("Hit Block on TOP!");
				getNewPositions(ye: true);
				snd.playOtherSound(landOn, 1f);
			}
		}
	}

	private void getNewPositions(bool ye)
	{
		Vector3 position = platform1.transform.position;
		Vector3 position2 = platform2.transform.position;
		target1 = new Vector3(platform1.transform.position.x, position2.y, platform1.transform.position.z) + Vector3.up * 2f;
		target2 = new Vector3(platform2.transform.position.x, position.y, platform2.transform.position.z) + Vector3.up * 2f;
		dir1 = (target1 - position).normalized;
		dir2 = (target2 - position2).normalized;
		if (ye)
		{
			moving = true;
		}
	}

	private void FixedUpdate()
	{
		movement();
	}
}
