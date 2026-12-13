using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralMapGenerator : MonoBehaviour
{
    public int mapWidth;
    public int mapHeight;

    public Tile tileA;        
    public Tile tileB;
    public Tilemap targetTilemap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    for(int i = 0; i < mapWidth; i++)
        {
            for(int j = 0; j < mapHeight; j++)
            {
                int random = Random.Range(0,2);
                targetTilemap.SetTile(new Vector3Int(i,j), random == 0 ? tileA : tileB);
            }
        }

        Camera camara = Camera.main;
        camara.transform.position = new Vector3(mapWidth/2f, mapHeight/2f, -10);

        
    }
   
}
