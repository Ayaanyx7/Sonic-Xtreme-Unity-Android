using UnityEngine;

public class MusicController : MonoBehaviour
{
	public AudioSource m;

	public float time;

	private void Start()
	{
		m = GetComponent<AudioSource>();
		time = m.clip.length;
	}

	private void Update()
	{
	}
}
