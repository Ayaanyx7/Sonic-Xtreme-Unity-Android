using UnityEngine;
using UnityEngine.UI;

public class ChristmasLevelManager : MonoBehaviour
{
	public Transform present;

	public Transform snowParticles;

	private Transform player;

	public Text hatTxt;

	public int hatCount;

	private void Start()
	{
	}

	private void Awake()
	{
		player = GameObject.FindGameObjectWithTag("Player").transform;
	}

	private void Update()
	{
		snowParticles.transform.position = player.position + Vector3.up * 5f;
		hatTxt.text = hatCount.ToString();
		_ = hatCount;
		_ = 3;
	}
}
