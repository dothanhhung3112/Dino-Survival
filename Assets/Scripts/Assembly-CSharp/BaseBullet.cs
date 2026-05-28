using UnityEngine;

public class BaseBullet : MonoBehaviour
{
	[SerializeField]
	protected Rigidbody rigid;

	[SerializeField]
	protected float speed = 20f;

	public float damage = 10f;

	[SerializeField]
	protected GameObject bulletObject;

	[SerializeField]
	protected GameObject hitFx;

	[HideInInspector]
	public bool isCriticalDamage;

    protected virtual void Awake()
    {
		rigid = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (rigid != null)
            rigid.velocity = new Vector3(base.transform.right.x, 0f, base.transform.right.z) * speed;
    }

    protected virtual void OnEnable()
    {
        if(rigid != null)
        rigid.velocity = new Vector3(base.transform.right.x, 0f, base.transform.right.z) * speed;

        if (bulletObject != null)
            bulletObject.SetActive(true);
        Invoke("DisableBullet", 3f);
    }

    private void OnCollisionEnter(Collision collision)
	{
		if (!(rigid.velocity == Vector3.zero))
		{
			rigid.velocity = Vector3.zero;
            if (collision.contactCount > 0)
            {
                transform.position = collision.GetContact(0).point;
            }

            if (collision.gameObject.CompareTag("Zombie") || collision.gameObject.CompareTag("ZombieBoss"))
            {
                if (collision.gameObject.TryGetComponent(out BaseHuman human))
                {
                    human.TakeDamage(damage, isCriticalDamage);
                }
            }
			bulletObject.SetActive(false);
            if ((transform.position - CameraTarget.instance.transform.position).sqrMagnitude < 25f * 25f)
            {
                hitFx.SetActive(true);
            }

			Invoke("DisableBullet", 1f);
		}
	}

	protected virtual void DisableBullet()
	{
		base.gameObject.SetActive(false);
	}
}
