using UnityEngine;
using UnityEngine.Events;

public class Bounce : MonoBehaviour
{
	public UnityEvent otherFunction;

	public float BounceSpeed;

	public void triggerEvent()
	{
		otherFunction.Invoke();
	}
}
