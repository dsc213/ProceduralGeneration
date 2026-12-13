using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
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


//metodo para suavizar la generacion del mapa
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
                        //añadimos los vecinos a una coleccion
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
                //en funcion de cual sea el mayor, hacemos que la tile actual se convierta en una de ese tipo, excepto si hay empate, que se mantiene igual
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


//metodo para eliminar las islas que quedan despues del suavizado
   public Tile[,] RemoveSmallIslands(Tile[,] tileMap)
    {
        //se recorre el mapa dado por parametro
        Tile[,] filteredMap = new Tile[tileMap.GetLength(0), tileMap.GetLength(1)];
        for(int i = 0; i < tileMap.GetLength(0); i++)
        {
            for(int j = 0; j < tileMap.GetLength(1); j++)
            {
                //se asignan variables auxiliares que ayudan a la legibilidad
                Tile actual = tileMap[i,j];
                int contador = 0;

                Tile arriba = null;
                Tile abajo = null;
                Tile izquierda = null;
                Tile derecha = null;

                //comprobamos que las que pueden estar fuera de rango no lo esten, en caso de que lo esten se quedan en null y se comprueba mas tarde
                if(i - 1 >= 0) arriba = tileMap[i - 1, j];
                if(i + 1 < tileMap.GetLength(0)) abajo = tileMap[i + 1, j];
                if(j - 1 >= 0) izquierda = tileMap[i, j - 1];
                if(j + 1< tileMap.GetLength(1)) derecha = tileMap[i, j + 1];

                //comprobamos cuantas tiles son iguales
                if(arriba == actual)
                {
                    contador += 1;
                }
                if(abajo == actual)
                {
                    contador += 1;
                }
                if(izquierda == actual)
                {
                    contador += 1;
                }
                if(derecha == actual)
                {
                    contador += 1;
                }

                //si el contador es menor o igual que 2 se hara el recuento y se modificara la tile, este valor se puede cambiar para hacerlo mas suave o menos suave
                if (contador <= 2)
                {
                    int countA = 0;
                    int countB = 0;
                    int countC = 0;
                    Tile[] vecinos = { arriba, abajo, izquierda, derecha };

                    //contamos cual es el tipo de tile que tiene mayoria alrededor
                    foreach (Tile t in vecinos)
                    {
                        if (t != null)
                        {
                            if (t == _posibleTiles[0])
                            {
                                countA += 1;
                            }
                            else if (t == _posibleTiles[1])
                            {
                                countB += 1;
                            }
                            else countC += 1;
                        }

                        
                    }
                    //en funcion de cual haya sido la de mayor tipo cambiamos la tile actual, si hay empate no se cambia
                    if (countA > countB && countA > countC)
                        {
                            filteredMap[i, j] = _posibleTiles[0];
                        }
                        else if (countB > countA && countB > countC)
                        {
                            filteredMap[i, j] = _posibleTiles[1];
                        }
                        else if (countC > countA && countC > countB)
                        {
                            filteredMap[i, j] = _posibleTiles[2];
                        }
                        else filteredMap[i, j] = actual;
                //en caso de que haya 3 o mas tiles iguales, no se cambia directamente
                }else filteredMap[i,j] = actual;

            }
        }

        return filteredMap;
    }
}
