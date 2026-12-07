using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
	private AudioSource aud;

	public AudioClip jump;

	public AudioClip jump2;

	public AudioClip spinDash;

	public AudioClip spinCharge;

	public AudioClip skid;

	public AudioClip roll;

	public AudioClip hurt;

	public AudioClip die;

	public AudioClip ring;

	public AudioClip loseRings;

	private void Start()
	{
		aud = GetComponent<AudioSource>();
		if (PlayerPrefs.HasKey("Volume"))
		{
			aud.volume = PlayerPrefs.GetFloat("Volume");
		}
		else
		{
			aud.volume = 1f;
		}
	}

	public void playSound(string sound)
	{
		switch (sound)
		{
		case "jump":
			aud.PlayOneShot(jump);
			break;
		case "spinDash":
			aud.PlayOneShot(spinDash);
			break;
		case "spinCharge":
			aud.PlayOneShot(spinCharge);
			break;
		case "roll":
			aud.PlayOneShot(roll, 0.4f);
			break;
		case "hurt":
			aud.PlayOneShot(hurt);
			break;
		case "die":
			aud.PlayOneShot(die);
			break;
		case "jump2":
			aud.PlayOneShot(jump2);
			break;
		case "skid":
			aud.PlayOneShot(skid);
			break;
		case "ring":
			aud.PlayOneShot(ring, 0.5f);
			break;
		case "loseRings":
			aud.PlayOneShot(loseRings);
			break;
		}
	}

	public void playOtherSound(AudioClip clip, float vol)
	{
		aud.PlayOneShot(clip, vol);
	}
}
