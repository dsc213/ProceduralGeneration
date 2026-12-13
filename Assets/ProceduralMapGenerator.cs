using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralMapGenerator : MonoBehaviour
{
    public int mapWidth;
    public int mapHeight;

    public Tile tileA;        
    public Tile tileB;
    public Tile tileC;
    public Tilemap targetTilemap;
    public int smoothIterations;
    public int islandFilterIterations;
    private Tile[] posibleTiles;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Tile[,] originalMap = new Tile[mapWidth, mapHeight];
        
        //se recorre el mapa y, en funcion de una probabilidad, se asigna a cada posicion un tipo de tile dada en el inspector
        for(int i = 0; i < mapWidth; i++)
        {
            for(int j = 0; j < mapHeight; j++)
            {
                int random = Random.Range(0,101);
                originalMap[i,j] = random < 25 ? tileA : random > 25 && random < 65 ? tileB : tileC;
            }
        }
        posibleTiles = new Tile[]{tileA, tileB, tileC};
        MapFilter filtro = new MapFilter(originalMap, posibleTiles);

        //se aplica el filtro de suavizado tantas veces como se diga en el inspector
        Tile[,] filteredMap = originalMap;
        for (int i = 0; i < smoothIterations; i++)
        {
            filteredMap = filtro.SmoothFilter(filteredMap);
        }
        //se aplica el filtro de pequeñas islas tantas veces como diga el inspector
        Tile[,] filteredIsles = filteredMap;
        for (int i = 0; i < islandFilterIterations; i++)
        {
            filteredIsles = filtro.RemoveSmallIslands(filteredIsles);
        }

        //se recorre la matriz que representa el mapa y se le van añadiendo las posiciones resultantes del ultimo filtrado
        for(int i = 0; i < filteredIsles.GetLength(0); i++)
        {
            for(int j = 0; j < filteredIsles.GetLength(1); j++)
            {
                targetTilemap.SetTile(new Vector3Int(i,j), filteredIsles[i,j]);
            }
        }
        //coloca la camara en el centro del mapa
        Camera camara = Camera.main;
        camara.transform.position = new Vector3(mapWidth/2f, mapHeight/2f, -10);

        
    }
   
}
