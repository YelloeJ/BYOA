using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject Ball;
    public float spawnRange;

    public float spawnInterval = 0.4f;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnBalls());
    }

    IEnumerator SpawnBalls()
    {
        while (true)
        {
            Vector3 spawnPos = gameObject.transform.position;
            spawnPos.x += Random.Range(-spawnRange, spawnRange);

            GameObject ball = Instantiate(Ball, spawnPos, Quaternion.identity);
            Destroy(ball, 5f);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
