using UnityEngine;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    private float timeToWait = 0;
    private float timeBetweenEnemies = 1f;
    [SerializeField] private GameObject enemy;
    [SerializeField] private float leftLimit, rightLimit;
    public Stack<GameObject> EnemiesStack = new Stack<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= timeToWait)
        {
            GameObject currentEnemy; //

            if (EnemiesStack.Count == 0)
            {
                currentEnemy = InstantiateNewEnemy(); //
            }
            else
            {
                Pop();
                Debug.Log("Nos gusta reciclar");
            }
            timeToWait = Time.time + timeBetweenEnemies;
        }            
        
    }

    public void Push(GameObject go)
    {
        EnemiesStack.Push(go);
        go.SetActive(false);
    }

    public GameObject Pop()
    {
        GameObject go = EnemiesStack.Pop();
        go.SetActive(true);
        go.transform.position = transform.position;
        //go.GetComponent<Rigidbody2D>().linearVelocityX = 5f;
        return go;
    }
    //
    public GameObject InstantiateNewEnemy() //
    {
        GameObject enem = Instantiate(enemy, transform.position, Quaternion.identity);
        return enem;
    }
    //
    /*
    public void InstantiateEnemies()
    {
        
        GameObject enem = Instantiate(enemy, transform.position, Quaternion.identity);
        enem.GetComponent<Enemy>()._enemyLimitPositionXNegative = leftLimit;
        enem.GetComponent<Enemy>()._enemyLimitPositionXPositive = rightLimit;
        //enem.GetComponent<Enemy>().OnMove();
        enem.GetComponent<Enemy>().spawner = this;
        
    }
    */
}
