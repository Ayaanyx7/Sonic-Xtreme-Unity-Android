using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
	public int health;

	public bool useCustomScript;

	public bool accurateBounce;

	public UnityEvent pingDeath;

	public UnityEvent pingHurt;

	private void Start()
	{
		if (health == 0)
		{
			health = 1;
		}
	}

	private void Update()
	{
	}

	public void killEnemy()
	{
		if (useCustomScript)
		{
			pingDeath.Invoke();
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void hitEnemy()
	{
		health--;
		if (health > 0)
		{
			if (useCustomScript)
			{
				pingHurt.Invoke();
			}
		}
		else
		{
			killEnemy();
		}
	}
}
