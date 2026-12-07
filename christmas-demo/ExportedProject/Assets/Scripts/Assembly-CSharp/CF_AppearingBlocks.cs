using System.Collections.Generic;
using UnityEngine;

public class CF_AppearingBlocks : MonoBehaviour
{
	public Transform waterFallBlock;

	public int index;

	public List<Transform> blocks;

	public Transform curBlock;

	private void Start()
	{
		waterFallBlock.gameObject.SetActive(value: false);
		foreach (Transform item in base.transform)
		{
			blocks.Add(item);
			item.GetComponentInChildren<CF_AppearBlockTrigger>().index = blocks.Count - 1;
		}
	}

	private void Update()
	{
		curBlock = blocks[index];
	}
}
