using UnityEngine;

public class CF_AppearBlockTrigger : MonoBehaviour
{
	private Vector3 ogPos;

	public bool activated;

	public Transform parent;

	private CF_AppearingBlocks ab;

	public int index;

	private void Start()
	{
		parent = base.transform.root.transform;
		ogPos = base.transform.parent.position;
		ab = parent.GetComponent<CF_AppearingBlocks>();
	}

	private void Update()
	{
		Vector3 position = ogPos + Vector3.up * 1.5f;
		if (activated)
		{
			base.transform.parent.position = position;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.transform.tag == "Player"))
		{
			return;
		}
		if (ab.index < ab.blocks.Count - 1)
		{
			if (ab.index == index)
			{
				ab.blocks[ab.index + 1].GetComponentInChildren<CF_AppearBlockTrigger>().activated = true;
				ab.index++;
			}
		}
		else
		{
			ab.waterFallBlock.gameObject.SetActive(value: true);
		}
	}
}
