using System.Collections.Generic;
using System.Linq;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class MapFilter
{
    private Tile[,] _tileMap;
    private Tile[] _posibleTiles;
    public MapFilter(Tile[,] tiles, Tile[] posibleTiles)
    {
        _tileMap = tiles;
        _posibleTiles = posibleTiles;
    }    

    public Tile[,] SmoothFilter(Tile[,] originalMap)
    {
        Tile[,] filteredMap = new Tile[originalMap.GetLength(0), originalMap.GetLength(1)];

        //recorre el mapa
        for (int y = 0; y < originalMap.GetLength(0); y++)
        {
            for (int x = 0; x < originalMap.GetLength(1); x++)
            {
                List<Tile> vecinos = new List<Tile>();

                //recorre los vecinos
                for (int i = y - 1; i <= y + 1; i++)
                {
                    
                    for (int j = x - 1; j <= x + 1; j++)
                    {
                        if (i == y && j == x)
                        {
                            continue;
                        }
                        if(i < 0 || j < 0 || i >= originalMap.GetLength(0) || j >= originalMap.GetLength(1))
                        {
                            continue;
                        }

                        vecinos.Add(originalMap[i, j]);
                    }
                }
                
                //contamos cuantos hay de cada
                int countA = 0;
                int countB = 0;
                int countC = 0;
                foreach(Tile t in vecinos)
                {
                    if(t == _posibleTiles[0])
                    {
                        countA += 1;        
                    }       
                    else if(t == _posibleTiles[1])
                    {
                        countB += 1;        
                    }       
                    else
                    {
                        countC += 1;        
                    }       
                }

                if(countA > countB && countA > countC)
                {
                    filteredMap[y,x] = _posibleTiles[0];
                }
                else if(countB > countA && countB > countC)
                {
                    filteredMap[y,x] = _posibleTiles[1];
                }
                else if (countC > countA && countC > countB) 
                { 
                    filteredMap[y, x] = _posibleTiles[2]; 
                }
                else filteredMap[y,x] = originalMap[y,x];

            }

        }



        return filteredMap;
    }

   
}
