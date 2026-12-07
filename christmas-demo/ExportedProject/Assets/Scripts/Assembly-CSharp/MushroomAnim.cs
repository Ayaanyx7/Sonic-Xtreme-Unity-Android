using UnityEngine;

public class MushroomAnim : MonoBehaviour
{
	private Transform player;

	private AudioSource aud;

	public GameObject animatedObj;

	private Animator anim;

	public AudioClip sMushroom;

	private bool done;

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

	public void playAnim()
	{
		anim.Play("Bounce");
		Debug.Log("PlayAnim!!!");
		aud = player.GetComponent<AudioSource>();
		aud.PlayOneShot(sMushroom);
	}
}
