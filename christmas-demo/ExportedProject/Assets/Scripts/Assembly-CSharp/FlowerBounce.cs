using UnityEngine;

public class FlowerBounce : MonoBehaviour
{
	private Transform player;

	private Animator anim;

	private AudioSource aud;

	public GameObject animatedObj;

	public AudioClip sFlower;

	private void Start()
	{
		Invoke("init", 0.1f);
	}

	private void init()
	{
		anim = animatedObj.GetComponent<Animator>();
		player = GameObject.FindGameObjectWithTag("Player").transform;
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			anim.Play("Bounce");
			aud = player.GetComponent<AudioSource>();
			aud.PlayOneShot(sFlower);
		}
	}
}
