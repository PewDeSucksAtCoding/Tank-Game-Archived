using UnityEngine;

public class GameManager : MonoBehaviour
{

    public UIController ui;
    public float score;
    public float scorePerTank;

    public static GameManager instance;

    private GameObject player;

    //Vihollisten t‰m‰nhetkinen m‰‰r‰
    //Vihollisten maksim‰‰r‰
    //Vihollisen peliobjekti
    private int enemyCurrentAmount;
    public int enemyMaxAmount;
    public GameObject enemyTank;
    public int enemyStartAmount;
    public Collider area;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0f;
        ui.SetScore(score);

        player = GameObject.FindGameObjectWithTag("Player");

        for(int i = 0; i < enemyStartAmount; i++)
        {
            Spawn();
        }
        enemyCurrentAmount = enemyStartAmount;
    }

    // Update is called once per frame
    void Update()
    {
        if(player == null)
        {
            ui.ShowEndScreen(score);
        }
    }

    //Vihollisten luonti

    private GameObject Spawn() 
    {
        Vector3 minPoint = area.bounds.min;
        Vector3 maxPoint = area.bounds.max;

        float randomx = Random.Range(minPoint.x, maxPoint.x);
        float randomz = Random.Range(minPoint.z, maxPoint.z);

        Vector3 position = new Vector3(randomx, maxPoint.y + 1, randomz);

        GameObject enemy = Instantiate(enemyTank, position, new Quaternion());

        return enemy;
    }


    //Vihollisen tuhoutuminen
    public void EnemyDestroyed()
    {
        Spawn();
        score += scorePerTank;
        ui.SetScore(score);
        //if(enemyCurrentAmount < enemyMaxAmount)
        {
            //Spawn();
            //enemyCurrentAmount++;
        }
    }

    //Energian p‰ivitys
    public void SetHealth(float currentHealth, float maxHealth)
    {
        ui.SetHealth(currentHealth, maxHealth);
    }

}
