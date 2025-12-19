using UnityEngine;

public class Health : MonoBehaviour
{

    public float maxHealth = 3f;
    private float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        if(gameObject.CompareTag("Player"))
        {
            GameManager.instance.SetHealth(currentHealth, maxHealth);
        }

    }


    public void ReduceHealth(float damage)
    {
        currentHealth -= damage;
        if (gameObject.CompareTag("Player"))
        {
            GameManager.instance.SetHealth(currentHealth, maxHealth);
        }



        if (currentHealth <= 0)
        {

            if (gameObject.CompareTag("Enemy"))
            {
                GameManager.instance.EnemyDestroyed();
            }

            Destroy(gameObject);
        }

    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
