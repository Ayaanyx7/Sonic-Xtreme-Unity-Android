using UnityEngine;

public class PlayASound : MonoBehaviour
{
	private Transform player;

	private PlayerSounds snd;

	public AudioClip sound;

	public float vol = 1f;

	private void Start()
	{
		Invoke("initReference", 0.05f);
	}

	private void initReference()
	{
		player = GameObject.FindGameObjectWithTag("Player").transform;
		snd = player.GetComponent<PlayerSounds>();
	}

	private void Update()
	{
	}

	public void playSound()
	{
		snd.playOtherSound(sound, vol);
	}
}
