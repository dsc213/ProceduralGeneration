using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralMapGenerator : MonoBehaviour
{
    public int mapWidth;
    public int mapHeight;

    public Tile tileA;        
    public Tile tileB;
    public Tile tileC;
    private Tile[] posibleTiles;
    public Tilemap targetTilemap;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Tile[,] originalMap = new Tile[mapWidth, mapHeight];
        Tile[,] filteredMap = new Tile[mapWidth, mapHeight];

        for(int i = 0; i < mapWidth; i++)
        {
            for(int j = 0; j < mapHeight; j++)
            {
                int random = Random.Range(0,101);
                originalMap[i,j] = random <= 25 ? tileA : random > 25 && random <= 65 ? tileB : tileC;
            }
        }
        posibleTiles = new Tile[]{tileA, tileB, tileC};
        MapFilter filtro = new MapFilter(originalMap, posibleTiles);
        filteredMap = filtro.SmoothFilter(originalMap);
        Tile[,] filtered2 = filtro.SmoothFilter(filteredMap);
        Tile[,] filtered3 = filtro.SmoothFilter(filtered2);
        Tile[,] filtered4 = filtro.SmoothFilter(filtered3);
        Tile[,] filtered5 = filtro.SmoothFilter(filtered4);
        Tile[,] filtered6 = filtro.SmoothFilter(filtered5);
        Tile[,] filtered7 = filtro.SmoothFilter(filtered6);
        Tile[,] filtered8 = filtro.SmoothFilter(filtered7);
        Tile[,] filtered9 = filtro.SmoothFilter(filtered8);
        Tile[,] filtered10 = filtro.SmoothFilter(filtered9);

        for(int i = 0; i < filteredMap.GetLength(0); i++)
        {
            for(int j = 0; j < filteredMap.GetLength(1); j++)
            {
                targetTilemap.SetTile(new Vector3Int(i,j), filtered10[i,j]);
            }
        }

        Camera camara = Camera.main;
        camara.transform.position = new Vector3(mapWidth/2f, mapHeight/2f, -10);

        
    }
   
}
