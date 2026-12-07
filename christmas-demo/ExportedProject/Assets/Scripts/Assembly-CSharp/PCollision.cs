using UnityEngine;

public class PCollision : MonoBehaviour
{
	private PlayerSounds aud;

	private PPhysics phys;

	private PUI ui;

	private ParticleManager pm;

	public AudioClip s_hitEnemy;

	public AudioClip s_collectRing;

	private bool onMovingPlatform;

	private void Awake()
	{
		phys = GetComponent<PPhysics>();
		ui = GetComponent<PUI>();
		aud = GetComponent<PlayerSounds>();
		pm = GetComponent<ParticleManager>();
	}

	private void Update()
	{
		movingPlatforms();
	}

	private void movingPlatforms()
	{
		string text = phys.returnGroundTag();
		GameObject gameObject = phys.returnGroundObj();
		if (text == "MovingPlatform")
		{
			base.transform.parent = gameObject.transform;
		}
		else
		{
			base.transform.parent = phys.playerParent;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		enemyTriggerCollision(other);
		objectTriggerCollision(other);
	}

	private void OnTriggerStay(Collider other)
	{
		enemyTriggerCollision(other);
	}

	private void OnCollisionEnter(UnityEngine.Collision collision)
	{
		enemyCollision(collision);
	}

	private void OnCollisionStay(UnityEngine.Collision collision)
	{
		enemyCollisionStay(collision);
	}

	private void enemyTriggerCollision(Collider enemy)
	{
		string text = enemy.transform.tag;
		Vector3 hitPoint = enemy.bounds.ClosestPoint(base.transform.position);
		checkCollisions(text, enemy.gameObject, hitPoint);
	}

	private void objectTriggerCollision(Collider obj)
	{
		string text = obj.transform.tag;
		if (text == "Ring")
		{
			obj.transform.gameObject.AddComponent<RingCollect>();
			ui.addRingCount(1);
			pm.ringTrigger();
			aud.playOtherSound(s_collectRing, 1f);
		}
	}

	private void enemyCollisionStay(UnityEngine.Collision enemy)
	{
		string text = enemy.transform.tag;
		enemy.collider.bounds.ClosestPoint(base.transform.position);
		enemy.gameObject.GetComponent<Enemy>();
		switch (text)
		{
		case "Enemy":
			if (!phys.returnJump())
			{
				phys.takeDamage();
			}
			break;
		case "Hurt":
			phys.takeDamage();
			break;
		case "Die":
			phys.die();
			break;
		}
	}

	private void enemyCollision(UnityEngine.Collision enemy)
	{
		string text = enemy.transform.tag;
		Vector3 hitPoint = enemy.collider.bounds.ClosestPoint(base.transform.position);
		checkCollisions(text, enemy.gameObject, hitPoint);
	}

	private void checkCollisions(string tag, GameObject enemy, Vector3 hitPoint)
	{
		Enemy component = enemy.GetComponent<Enemy>();
		switch (tag)
		{
		case "Enemy":
			if (phys.returnJump() || phys.returnRoll())
			{
				component.hitEnemy();
				aud.playOtherSound(s_hitEnemy, 1f);
				if (!phys.returnRoll())
				{
					if (component.accurateBounce)
					{
						phys.bounceAccurate(25f, Vector3.zero, enemy.transform.position);
					}
					else
					{
						phys.bounceUp(25f);
					}
				}
			}
			else
			{
				phys.takeDamage();
			}
			break;
		case "Hurt":
			phys.takeDamage();
			break;
		case "Die":
			phys.die();
			break;
		}
	}
}
