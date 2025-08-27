using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speedMin = 15f;
    [SerializeField] float speedMax = 20f;
    [SerializeField] Transform player;
    Vector3 playerPosition;
    float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        gameObject.SetActive(false);
    }

    void Start()
    {
        playerPosition = player.transform.position;
        speed = UnityEngine.Random.Range(speedMin, speedMax);
    }

    // Update is called once per frame
    void Update()
    {
        MoveProjectile();
        DestroyWhenReached();
    }

    void MoveProjectile()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, speed * Time.deltaTime);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject);
        }
    }
}
