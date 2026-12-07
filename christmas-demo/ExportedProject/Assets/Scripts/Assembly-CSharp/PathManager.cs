using UnityEngine;

public class PathManager : MonoBehaviour
{
	public Transform AnimatedPathObject;

	public Transform CollisionPathObject;

	public Transform PathNodeParent;

	public Transform button;

	public void activate()
	{
		AnimatedPathObject.GetComponent<Animator>().Play("pathGo");
		if (CollisionPathObject != null)
		{
			CollisionPathObject.GetComponent<MeshCollider>().enabled = true;
		}
		Movement component = GameObject.FindGameObjectWithTag("Player").GetComponent<Movement>();
		component.nodeParent = PathNodeParent;
		component.pathManagerObj = base.transform;
		PathNodeParent.gameObject.SetActive(value: true);
	}

	public void deactivate()
	{
		AnimatedPathObject.GetComponent<Animator>().Play("pathBack");
		if (CollisionPathObject != null)
		{
			CollisionPathObject.GetComponent<MeshCollider>().enabled = false;
		}
		PathNodeParent.gameObject.SetActive(value: false);
		button.GetComponent<Button>().deactivate();
	}
}
