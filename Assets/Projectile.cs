using UnityEngine;

public class Projectile : MonoBehaviour
{
    
    public float speed;
    public float time;

    private float t;

    public string shooterTag;
    public GameObject explosion;
    public float damage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
        t = time;
    }

    // Update is called once per frame
    void Update()
    {
        t -= Time.deltaTime;

        if (t < 0)
        {
            Explode();
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Tube") && !other.CompareTag(shooterTag))
        {
            Explode();
        }
        
    }


    private void Explode()
    {
        //Kun ammus räjähtää, paljon ammus tekee "vahinkoa" ympärillä oleviin kohteisiin
        Collider[] colliders = Physics.OverlapSphere(transform.position, 2);

        for (int i = 0; i < colliders.Length; i++)
        {
            Health health = colliders[i].GetComponent<Health>();
            if (health != null)
            {
                health.ReduceHealth(damage);
            }
        }

        Instantiate(explosion, transform.position, new Quaternion());
        Destroy(gameObject);
    }



}
