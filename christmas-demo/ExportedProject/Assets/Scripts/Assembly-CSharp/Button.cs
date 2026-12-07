using UnityEngine;
using UnityEngine.Events;

public class Button : MonoBehaviour
{
	public Vector3 pushDir;

	public UnityEvent buttonEvent;

	private AudioSource aud;

	public GameObject eventObj;

	public bool pushed;

	public bool eventObjOrPath;

	public Texture darkMat;

	public Texture lightUpMat;

	private Renderer rend;

	public AudioClip buttonClip;

	private void Start()
	{
		rend = GetComponent<Renderer>();
		aud = GetComponent<AudioSource>();
		_ = aud.volume;
		if (PlayerPrefs.HasKey("Volume"))
		{
			aud.volume = PlayerPrefs.GetFloat("Volume");
		}
		else
		{
			aud.volume = 1f;
		}
	}

	private void Update()
	{
	}

	public void Activate()
	{
		aud.PlayOneShot(buttonClip);
		base.transform.position += pushDir / 2f;
		Material material = rend.materials[1];
		material.SetTexture("_MainTex", lightUpMat);
		rend.materials[1] = material;
		if (!eventObjOrPath)
		{
			PathManager component = eventObj.GetComponent<PathManager>();
			component.activate();
			component.button = base.transform;
		}
		else
		{
			buttonEvent.Invoke();
		}
	}

	private bool checkPlayerFront()
	{
		bool result = false;
		if (Physics.SphereCast(base.transform.position + base.transform.forward, 1f, base.transform.forward, out var hitInfo, 2f) && hitInfo.transform.tag == "Player")
		{
			result = true;
		}
		return result;
	}

	public void deactivate()
	{
		base.transform.position -= pushDir / 2f;
		Material material = rend.materials[1];
		material.SetTexture("_MainTex", darkMat);
		rend.materials[1] = material;
		pushed = false;
	}
}
