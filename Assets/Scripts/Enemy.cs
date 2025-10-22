using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _enemyRigidbody;
    //public Transform[] _enemyLimitPositionsX;
    public float _enemyLimitPositionXPositive = 5f;
    public float _enemyLimitPositionXNegative = -5f;
    //[SerializeField] private Transform _enemyPositionX;
    //[SerializeField] private float _enemyLimitPositionY = 5;
    [SerializeField] private Vector3 actualPosition;
    public Spawner spawner;
    //
    public void Awake()
    {
        if (_enemyRigidbody == null)
        {
            _enemyRigidbody = GetComponent<Rigidbody2D>();
        }
    }
    //
    private void Start()
    {
        if (_enemyRigidbody == null)
        {
            _enemyRigidbody = GetComponent<Rigidbody2D>();
        }
        OnMove();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 6)
        {
            GameOver();
        } 
        else if (collision.gameObject.layer == 8)
        {
            Destroy(collision.gameObject);
            spawner.Push(gameObject);
        }
    }

    public void GameOver()
    {
        Debug.Log("GameOver");
    }

    /*
    private void Awake()
    {
        _enemyRigidbody = GetComponent<Rigidbody2D>();
        _enemyPositionX = GetComponent<Transform>();
    }
    */
    
    private void Update()
    {
       
        if (transform.position.x <= _enemyLimitPositionXPositive && _enemyRigidbody.linearVelocityX >= 0)
        {
            _enemyRigidbody.linearVelocityX = 5;
        } 
        else if (transform.position.x > _enemyLimitPositionXPositive && _enemyRigidbody.linearVelocityX > 0)
        {
            transform.position = new Vector3(_enemyLimitPositionXPositive, transform.position.y, transform.position.z);
            _enemyRigidbody.linearVelocityX = -5;
            transform.position = new Vector3(transform.position.x, transform.position.y - 0.1f); //
        } 
        else if (transform.position.x >= _enemyLimitPositionXNegative && _enemyRigidbody.linearVelocityX < 0)
        {
            _enemyRigidbody.linearVelocityX = -5;
        }
        else if (transform.position.x < _enemyLimitPositionXNegative && _enemyRigidbody.linearVelocityX <= 0)
        {
            transform.position = new Vector3(_enemyLimitPositionXNegative, transform.position.y, transform.position.z);
            
            _enemyRigidbody.linearVelocityX = 5; 
            
            transform.position = new Vector3(transform.position.x, transform.position.y - 0.1f);
        }

        //
        if (transform.position.y < -10f) 
        {
            if (spawner != null)
            {
                spawner.Push(gameObject); 
            }
            else
            {
                
                Destroy(gameObject);
            }
        }
        //

        /*
        // Moure d'esquerra a dreta
        if (transform.position.x <= _enemyLimitPositionXPositive && _enemyRigidbody.linearVelocityX > 0)
        {
            _enemyRigidbody.linearVelocityX = 5;
        }
        // Moure de dreta a esquerra
        else if (transform.position.x > _enemyLimitPositionXPositive && _enemyRigidbody.linearVelocityX > 0)
        {
            transform.position = new Vector3(_enemyLimitPositionXPositive, transform.position.y, transform.position.z);
            _enemyRigidbody.linearVelocityX = -5;
        }
        else if (transform.position.x >= _enemyLimitPositionXNegative && _enemyRigidbody.linearVelocityX < 0)
        {
            _enemyRigidbody.linearVelocityX = -5;
        }
        else if (transform.position.x < _enemyLimitPositionXNegative && _enemyRigidbody.linearVelocityX < 0)
        {
            transform.position = new Vector3(_enemyLimitPositionXNegative, transform.position.y, transform.position.z);
            _enemyRigidbody.linearVelocityX = 5;
            transform.position = new Vector3(transform.position.x, transform.position.y - 0.1f);
        }
        */
    }

    public void OnMove()
    {
        // Velocitat inicial
        _enemyRigidbody.linearVelocityX = 5f;
    }

    /*
    public void OnTriggerEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            Destroy(gameObject, .1f);
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            Destroy(gameObject, .1f);
        }
    } */
}
