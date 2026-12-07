using System.Collections;
using UnityEngine;

public class TitleCardsBehaviour : MonoBehaviour
{
	private Transform player;

	public Transform lvlname;

	public Transform act;

	private bool trigger1;

	private bool trigger2;

	private float add1;

	private float add2;

	private void Start()
	{
		StartCoroutine(triggerName(2.5f));
		add1 = 1f;
		add2 = 1f;
	}

	private void Update()
	{
		if (trigger1)
		{
			lvlname.transform.position += Vector3.forward * 20f * 2f * Time.deltaTime;
			lvlname.transform.position += Vector3.up * 0.25f * add1 * 2f * Time.deltaTime;
			add1++;
		}
		if (trigger2)
		{
			act.transform.position += Vector3.back * 0.25f * add2 * 2f * Time.deltaTime;
			act.transform.position += Vector3.up * 5f * 2f * Time.deltaTime;
			add2++;
		}
	}

	private IEnumerator triggerName(float sec)
	{
		yield return new WaitForSeconds(sec);
		trigger1 = true;
		StartCoroutine(triggerAct(2.5f));
	}

	private IEnumerator triggerAct(float sec)
	{
		yield return new WaitForSeconds(sec);
		trigger2 = true;
		StartCoroutine(kill(10f));
	}

	private IEnumerator kill(float sec)
	{
		yield return new WaitForSeconds(sec);
		Object.Destroy(base.gameObject);
	}
}
