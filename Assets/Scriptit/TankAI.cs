using UnityEngine;

public class TankAI : MonoBehaviour
{
    public Transform player;
    public Transform turret; // Tykkitorni
    public float moveSpeed = 5f;
    public float turnSpeed = 100f;
    public float turretTurnSpeed = 50f; // Tykkitornin kääntymisnopeus
    public float shootingRange = 10f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1f;

    private float nextFireTime;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        FollowPlayer();
        RotateTurret();
        TryToShoot();
    }

    private void FollowPlayer()
    {
        // K��nnet��n tankki kohti pelaajaa
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);

        // Liikutaan kohti pelaajaa
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    private void RotateTurret()
    {
        // K��nnet��n tykkitorni kohti pelaajaa
        Vector3 direction = (player.position - turret.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        turret.rotation = Quaternion.Slerp(turret.rotation, lookRotation, Time.deltaTime * turretTurnSpeed);
    }

    private void TryToShoot()
    {
        // Tarkistetaan, onko pelaaja ampumaet�isyydell�
        if (Vector3.Distance(transform.position, player.position) <= shootingRange && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    private void Shoot()
    {
        // Luodaan luoti ja ammutaan se kohti pelaajaa
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Projectile>().shooterTag = tag;
    }
}
