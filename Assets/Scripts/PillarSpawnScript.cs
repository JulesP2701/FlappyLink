using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class PillarSpawnScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject PillarsPrefab;
	float Timer = 0;
    public GameObject SpawnPillars; 
	
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Timer += Time.deltaTime;
		if (Timer >= 2)
		{
          Timer = 0;
			Console.WriteLine("Spawn");
             SpawnPillar();
		}
  

	}
    private void SpawnPillar()
    {
		Vector3 spawnPosition = new Vector3(transform.position.x, transform.position.y + Random.Range(-1.5f, 1.5f), 0);
		Instantiate(PillarsPrefab, spawnPosition, Quaternion.identity);
        
	}
}
