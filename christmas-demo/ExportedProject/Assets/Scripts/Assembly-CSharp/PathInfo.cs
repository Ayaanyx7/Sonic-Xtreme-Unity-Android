using System.Collections.Generic;
using UnityEngine;

public class PathInfo : MonoBehaviour
{
	public float pathSpd;

	public int pathCount;

	public List<Transform> nodes;

	public bool turnOffAfter;

	public bool endAir;

	public bool starParticles;

	public Transform pathManager;

	private void Start()
	{
		foreach (Transform item in base.transform)
		{
			nodes.Add(item);
		}
		pathCount = nodes.Count;
	}

	private void Update()
	{
	}
}
