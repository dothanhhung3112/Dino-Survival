using HuynnLib;
using UnityEngine;

public class SMGSurvivor : SoldierSurvivor
{
	[SerializeField]
	private float spread = 7f;

	[SerializeField]
	private float spreadSpeed = 2f;

	private float currentSpreadDirection;

	protected override void AddBullet()
	{
        GameObject baseBullet = LazyPooling.Instant.GetObj(bulletPrefab);
        baseBullet.transform.SetPositionAndRotation(bulletsSpawn.transform.position, bulletsSpawn.transform.rotation);
		if (currentSpreadDirection >= spread || currentSpreadDirection <= 0f - spread)
		{
			spreadSpeed *= -1f;
		}
		currentSpreadDirection += spreadSpeed;

        Quaternion spreadRot = Quaternion.Euler(0f, currentSpreadDirection, 0f);
        baseBullet.transform.rotation = bulletsSpawn.transform.rotation * spreadRot;

        baseBullet.gameObject.SetActive(true);
        SetBulletDamage(baseBullet);

        bulletsSpawn.Play();
		SoundManager.Instance.PlaySound(shotSounds[Random.Range(0, shotSounds.Length)]);
		if ((bool)animator && shootExists)
		{
			animator.SetBool("Shoot", true);
		}
	}
}
