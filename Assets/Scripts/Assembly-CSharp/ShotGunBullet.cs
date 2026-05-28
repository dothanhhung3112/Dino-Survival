using UnityEngine;

public class ShotGunBullet : MonoBehaviour
{
	public float damage = 25f;

	[SerializeField]
	private float spread = 25f;

	[SerializeField]
	private float lifetime = 3f;

	[HideInInspector]
	public bool isCriticalDamage;

	BaseBullet[] componentsInChildren;

    private void Awake()
    {
		componentsInChildren = GetComponentsInChildren<BaseBullet>(true);
    }

    private void OnEnable()
	{
		float num = spread * 2f / (float)componentsInChildren.Length;
		float num2 = (0f - num) * (float)(componentsInChildren.Length / 2);
		BaseBullet[] array = componentsInChildren;
		foreach (BaseBullet baseBullet in array)
		{
			baseBullet.transform.localPosition = Vector3.zero;
			baseBullet.transform.localRotation = Quaternion.identity;
			baseBullet.damage = damage;
			baseBullet.isCriticalDamage = isCriticalDamage;
			baseBullet.transform.Rotate(0f, num2 + Random.Range(-3f, 3f), 0f);
			num2 += num;
			baseBullet.gameObject.SetActive(true);
		}
        Invoke("DisableBullet", lifetime);
    }

    protected void DisableBullet()
    {
        base.gameObject.SetActive(false);
    }
}
