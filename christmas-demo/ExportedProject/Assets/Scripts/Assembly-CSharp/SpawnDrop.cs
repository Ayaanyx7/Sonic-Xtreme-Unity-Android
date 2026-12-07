using System.Collections;
using UnityEngine;

public class SpawnDrop : MonoBehaviour
{
	public GameObject waterDrop;

	public GameObject gameobject;

	public float cTime;

	public float sTime;

	private void Start()
	{
		StartCoroutine(timetoSpawn());
	}

	private void Update()
	{
	}

	private IEnumerator timetoSpawn()
	{
		yield return new WaitForSeconds(sTime);
		StartCoroutine(Spawn());
	}

	private IEnumerator Spawn()
	{
		yield return new WaitForSeconds(cTime);
		Object.Instantiate(waterDrop, base.transform.position, base.transform.rotation).transform.parent = gameobject.transform.parent;
		StartCoroutine(Spawn());
	}
}
