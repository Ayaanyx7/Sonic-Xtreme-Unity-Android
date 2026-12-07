using UnityEngine;

public class XmasSpider : MonoBehaviour
{
	public float AttackRadius = 22f;

	public float MoveSpeed = 2f;

	public TextureAnimation[] SpiderPartAnims;

	private Vector3 lastPosition = Vector3.zero;

	private void FixedUpdate()
	{
		Vector3 position = GameObject.FindGameObjectWithTag("Player").transform.position;
		if (Vector3.Distance(base.transform.position, position) < AttackRadius)
		{
			Vector3 vector = Vector3.MoveTowards(base.transform.position, position, MoveSpeed * Time.fixedDeltaTime);
			base.transform.position = new Vector3(vector.x, base.transform.position.y, vector.z);
		}
		float magnitude = (base.transform.position - lastPosition).magnitude;
		float value = 0.5f - magnitude * 3.2f;
		for (int i = 0; i < SpiderPartAnims.Length; i++)
		{
			SpiderPartAnims[i].animationSpeed = Mathf.Clamp(value, 0.05f, 100f);
		}
		lastPosition = base.transform.position;
	}

	public void takeDamage()
	{
	}

	public void freeze()
	{
	}

	public void die()
	{
	}
}
