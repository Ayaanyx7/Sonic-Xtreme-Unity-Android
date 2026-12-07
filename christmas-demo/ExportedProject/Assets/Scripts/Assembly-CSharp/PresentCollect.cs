using UnityEngine;

public class PresentCollect : MonoBehaviour
{
	public ChristmasLevelManager manage;

	private MeshRenderer rend;

	private UIManager ui;

	private Transform player;

	private Collider coll;

	private bool collected;

	private void Start()
	{
		ui = GameObject.FindGameObjectWithTag("Player").GetComponent<UIManager>();
		player = GameObject.FindGameObjectWithTag("Player").transform;
		coll = GetComponent<BoxCollider>();
		rend = GetComponent<MeshRenderer>();
		coll.enabled = false;
		rend.enabled = false;
	}

	private void Update()
	{
		if (ui.hatCount == 3 && !rend.enabled)
		{
			coll.enabled = true;
			rend.enabled = true;
		}
		Vector3.Distance(base.transform.position, player.position);
		_ = 2f;
		if (collected)
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.zero, 6f * Time.deltaTime);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Debug.Log("Collected Present!");
			collect();
		}
	}

	public void collect()
	{
		if (!collected)
		{
			Debug.Log("Collected Present!");
			coll.enabled = false;
			collected = true;
			player.GetComponent<Collision>().winLevel();
		}
	}
}
