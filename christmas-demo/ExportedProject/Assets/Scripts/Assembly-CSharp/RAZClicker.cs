using UnityEngine;

public class RAZClicker : MonoBehaviour
{
	private AudioSource m;

	public bool clicked;

	public GameObject clickCol;

	public GameObject next;

	private GrantAccessRAZ r;

	private void Start()
	{
		m = GetComponent<AudioSource>();
		clicked = false;
		r = clickCol.GetComponent<GrantAccessRAZ>();
	}

	private void Update()
	{
	}

	public void Clicked()
	{
		if (!clicked)
		{
			m.Play();
			clicked = true;
			r.clicks++;
			next.SetActive(value: true);
		}
	}
}
