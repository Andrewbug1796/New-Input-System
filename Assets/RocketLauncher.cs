using UnityEngine;

public class RocketLauncher : Gun
{
    [Header("Rocket Launcher Stats")]
    [SerializeField] float projectileSpeed = 20f;
    [SerializeField] float projectileLifetime = 4f;
    [SerializeField] float damage = 40f;
    [SerializeField] float knockback = 10f;

    public override bool AttemptFire()
    {
        if (!base.AttemptFire())
            return false;

        ammo--;
        elapsed = 0f;

        if (anim != null)
            anim.SetTrigger("Fire");

        GameObject rocketObj = Instantiate(bulletPrefab, gunBarrelEnd.position, gunBarrelEnd.rotation);

        RocketProjectile rocket = rocketObj.GetComponent<RocketProjectile>();
        if (rocket != null)
        {
            rocket.Initialize(damage, projectileSpeed, projectileLifetime, knockback);
        }

        return true;
    }
}