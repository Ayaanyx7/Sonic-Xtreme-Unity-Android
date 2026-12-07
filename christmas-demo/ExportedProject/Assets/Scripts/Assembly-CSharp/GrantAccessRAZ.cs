using UnityEngine;

public class GrantAccessRAZ : MonoBehaviour
{
	public AudioClip done;

	private AudioSource m;

	public float clicks;

	public GameObject fade;

	public bool once;

	public bool gotoRAZ;

	private FadeEnd f;

	private void Start()
	{
		clicks = 0f;
		once = false;
		f = fade.GetComponent<FadeEnd>();
		m = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (clicks == 4f && !once)
		{
			once = true;
			gotoRAZ = true;
			m.PlayOneShot(done);
		}
	}
}
