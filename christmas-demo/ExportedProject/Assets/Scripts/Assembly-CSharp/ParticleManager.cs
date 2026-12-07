using System.Collections;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
	private Movement move;

	public Transform spinDashSmoke;

	public Transform invincibility;

	public Transform ringStar;

	public Transform enemySmoke;

	public Transform waterSplash;

	private ParticleSystem spinSmokeParticles;

	private ParticleSystem ringStarParticles;

	private ParticleSystem invincibilityParticles;

	private ParticleSystem enemySmokeParticles;

	private ParticleSystem waterSplashParticles;

	private bool ringSpark;

	private void Start()
	{
		move = GetComponent<Movement>();
		spinSmokeParticles = spinDashSmoke.GetComponent<ParticleSystem>();
		ringStarParticles = ringStar.GetComponent<ParticleSystem>();
		invincibilityParticles = invincibility.GetComponent<ParticleSystem>();
		enemySmokeParticles = enemySmoke.GetComponent<ParticleSystem>();
		waterSplashParticles = waterSplash.GetComponent<ParticleSystem>();
		ringStarParticles.Stop();
		invincibilityParticles.Stop();
		enemySmokeParticles.Stop();
		waterSplashParticles.Stop();
	}

	private void Update()
	{
		spinDashParticleCheck();
		ringParticleCheck();
		invincibilityParticleCheck();
		waterSplashParticleCheck();
	}

	private void waterSplashParticleCheck()
	{
		if (move.groundTag == "ShallowWater" && move.ground && !move.followingPath)
		{
			if (waterSplashParticles.isStopped)
			{
				waterSplashParticles.Play();
			}
		}
		else
		{
			waterSplashParticles.Stop();
		}
	}

	private void spinDashParticleCheck()
	{
		if (move.spinDash)
		{
			if (spinSmokeParticles.isStopped)
			{
				spinSmokeParticles.Play();
			}
		}
		else
		{
			spinSmokeParticles.Stop();
		}
	}

	private void ringParticleCheck()
	{
		if (ringSpark)
		{
			if (ringStarParticles.isStopped)
			{
				ringStarParticles.Play();
			}
		}
		else if (ringStarParticles.isPlaying)
		{
			ringStarParticles.Stop();
		}
	}

	private void invincibilityParticleCheck()
	{
		if (move.invincible || move.addStarPath)
		{
			if (invincibilityParticles.isStopped)
			{
				invincibilityParticles.Play();
			}
		}
		else if (invincibilityParticles.isPlaying)
		{
			invincibilityParticles.Stop();
		}
	}

	public IEnumerator startEnemySmoke(float sec)
	{
		enemySmokeParticles.Play();
		yield return new WaitForSeconds(0.1f);
		enemySmokeParticles.Stop();
	}

	public void startParticles(string particles)
	{
		if (!(particles == "spindash"))
		{
			_ = particles == "ring";
		}
	}

	public void ringTrigger()
	{
		ringSpark = true;
		StartCoroutine(disableRingSpark(1f));
	}

	public IEnumerator disableRingSpark(float time)
	{
		yield return new WaitForSeconds(time);
		ringSpark = false;
	}

	public IEnumerator timer(float time, int index)
	{
		yield return new WaitForSeconds(time);
		switch (index)
		{
		case 0:
			spinSmokeParticles.Stop();
			break;
		case 1:
			ringSpark = false;
			break;
		}
	}
}
