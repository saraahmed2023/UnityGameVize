using UnityEngine;
using System.Collections;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public float xMin = -3.5f, xMax = 3.5f;
    public float spawnInterval = 1.2f;

    bool spawning = true;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(0.5f);
        while (spawning)
        {
            float x = Random.Range(xMin, xMax);
            Vector3 pos = new Vector3(x, transform.position.y, 0f);
            Instantiate(ballPrefab, pos, Quaternion.identity);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void StopSpawning()
    {
        spawning = false;
    }
}