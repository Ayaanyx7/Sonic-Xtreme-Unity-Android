using System;
using UnityEngine;

public class DeathType : MonoBehaviour
{
	[Serializable]
	public enum deathType
	{
		Default = 0,
		Drown = 1,
		Freeze = 2
	}

	public deathType death;
}
