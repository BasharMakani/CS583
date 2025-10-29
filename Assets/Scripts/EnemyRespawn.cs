using UnityEngine;

public class EnemyRespawn : MonoBehaviour
{   
    
    [Header("Normal Enemy Spawn")]
    [SerializeField] private GameObject enemyPrefab;        //Prefab for enemies
    [SerializeField] private Transform[] respawnPoints;     //spawn location for enemies
    [SerializeField] private float cooldown = 2f;           //cd between enemy spawns
    [SerializeField] private float cooldownDecreaseRate = .05f;//cd decrease rate as game goes on
    [SerializeField] private float cooldownCap = .7f;          // cap on decrease rate

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;            //Boss prefab
    [SerializeField] private Transform bossSpawnPoint;         //boss repsawn point
    [SerializeField] private float bossSpawnTime = 120f;       //Boss Spawn time

    private float timer;                                       // spawn timer for normal enemies
    private float elapsedTime;                                 //tracks level ongoing time
    private bool bossSpawned = false;                          //checks if boss has spawned
    private bool allowNormalSpawns = true;                     //wheather enemies are allowed to spawn depending on boss is up or nto
    private bool gameEnded = false;                            //checks if boss is dead to end game

    private Transform player;                                  //to spawn enemies on both sides player is facing

    private void Awake()
    {
        player = FindFirstObjectByType<Player>().transform;    //finds player to point enemies spawning in correct direction
        AudioManager.instance.PlayMainGameMusic();             //starts gameplay loop
    }

    private void Update()                                     
    {
        if (gameEnded)                                      //after boss is defeated stops game
            return;

        elapsedTime += Time.deltaTime;                       // Track how long the round has been running

        if (!bossSpawned && elapsedTime >= bossSpawnTime)   //bosstime check to spawn boss
        {
            SpawnBoss();
        }

        if (allowNormalSpawns)                              //handles normal enemy spawning
        {
            timer -= Time.deltaTime;

            if (timer < 0)
            {
                timer = cooldown;
                CreateNewEnemy();

                cooldown = Mathf.Max(cooldownCap, cooldown - cooldownDecreaseRate);
            }
        }
    }

    private void CreateNewEnemy()                       //spawns enemy at random spawn point
    {
        if (enemyPrefab == null || respawnPoints.Length == 0)
            return;

        int respawnPointIndex = Random.Range(0, respawnPoints.Length);          //chooses a random spawn point from list
        Vector3 spawnPoint = respawnPoints[respawnPointIndex].position;

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint, Quaternion.identity);    //creates the enemy

        bool createdOnTheRightSide = spawnPoint.x > player.position.x;  //flips enemy depending on which side of player its spawned on

        if (createdOnTheRightSide)
        {
            newEnemy.GetComponent<Enemy>().flip();
        }
    }

    private void SpawnBoss()        //spawns the boss stops normal enemy spawns and plays boss music
    {
    bossSpawned = true;
    allowNormalSpawns = false;

    if (bossPrefab == null)
        return;

    Vector3 spawnPoint = bossSpawnPoint != null ? bossSpawnPoint.position : player.position + new Vector3(4f, 0f, 0f);

    Instantiate(bossPrefab, spawnPoint, Quaternion.identity);

    AudioManager.instance.PlayBossMusic();
    }   


    public void BossDefeated()           // Called by the Boss when it dies
    {
        gameEnded = true;
        allowNormalSpawns = false;
    }
}
