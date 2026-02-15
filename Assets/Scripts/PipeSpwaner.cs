using UnityEngine;

public class PipeSpawner : MonoBehaviour // 오타 수정: Spwaner -> Spawner
{
    public GameObject PipePrefab;
    public float SpawnRateSec = 2f;
    public float RandomYMaxOffset = 10f;
    public float RandomYMinOffset = 0;
    
 

    private float _timer = 0f;

    void Update()
    {
        _timer += Time.deltaTime;

        if (_timer > SpawnRateSec)
        {
      
            float randomY = Random.Range(RandomYMinOffset, RandomYMaxOffset);

         
            Vector3 spawnPos = new Vector3(10, randomY, 0);


            Instantiate(PipePrefab, spawnPos, Quaternion.identity);
            
            Debug.Log($"파이프 생성 위치: {spawnPos}");
            _timer = 0;
        }
    }
}