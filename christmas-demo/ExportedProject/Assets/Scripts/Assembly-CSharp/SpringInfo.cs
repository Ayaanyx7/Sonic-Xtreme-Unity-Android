using System.Collections;
using UnityEngine;

public class SpringInfo : MonoBehaviour
{
	public AudioClip clip;

	public float springSpd;

	private SkinnedMeshRenderer rend;

	public bool goingUp;

	private float weight;

	private float realWeight;

	private void Start()
	{
		rend = GetComponent<SkinnedMeshRenderer>();
	}

	private void Update()
	{
		rend.SetBlendShapeWeight(0, realWeight);
		realWeight = Mathf.Lerp(realWeight, weight, 30f * Time.deltaTime);
	}

	public void activateSpring()
	{
		weight = 100f;
		StartCoroutine(wait(0.25f));
	}

	private IEnumerator wait(float sec)
	{
		yield return new WaitForSeconds(sec);
		weight = 0f;
	}
}
