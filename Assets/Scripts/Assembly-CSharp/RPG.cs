using UnityEngine;

public class RPG : Mine
{
	[SerializeField]
	private int speed = 15;

	protected override void Start()
	{
		rigid.velocity = new Vector3(base.transform.right.x, 0f, base.transform.right.z) * speed;
	}

    protected override void OnEnable()
    {
        Invoke("BangNow", bangTimeout);
        if (rigid != null)
            rigid.velocity = new Vector3(base.transform.right.x, 0f, base.transform.right.z) * speed;

        if (rigid == null)
            rigid = GetComponent<Rigidbody>();
    }
}
