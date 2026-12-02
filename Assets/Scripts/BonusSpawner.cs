using UnityEngine;

public class BonusSpawner : MonoBehaviour
{
    public GameObject bonusPrefab;
    public Terrain terrain;
    public int numberOfBonuses = 30;
    public float heightOffset = 0.5f;
    void Start()
    {
        SpawnBonuses();
    }

    
    void SpawnBonuses()
    {
        TerrainData terrainData= terrain.terrainData;
        Vector3 TerrainPos= terrain.transform.position;
        for (int i=0;i<numberOfBonuses;i++) {
            float randomX = Random.Range(0,terrainData.size.x);
            float randomZ= Random.Range(0,terrainData.size.z);
            float worldX = TerrainPos.x + randomX;
            float worldZ= TerrainPos.z + randomZ;
            float terrainHeight = terrain.SampleHeight(new Vector3(worldX, 0, worldZ));
            float worldY = TerrainPos.y + terrainHeight + heightOffset;
            Vector3 spawnPosition= new Vector3(worldX, worldY,worldZ);
            Instantiate(bonusPrefab, spawnPosition, Quaternion.identity, transform);
        }
    }
}
