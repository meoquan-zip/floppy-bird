using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    public GameObject pillarPrefab;
    public float spawnInterval = 4f;
    public float spawnHeightOffset = 8f;
    private float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // spawnPillar();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0f)
        {
            spawnPillar();
            timer = spawnInterval;
        }
        else
        {
            timer -= Time.deltaTime;
        }
    }

    void spawnPillar()
    {
        float randomHeight = Random.Range(-spawnHeightOffset, spawnHeightOffset);
        Instantiate(pillarPrefab, new Vector3(40, randomHeight, 0), Quaternion.identity);
    }
}
