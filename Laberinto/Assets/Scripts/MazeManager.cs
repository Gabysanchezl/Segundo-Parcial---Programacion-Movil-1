// ==========================================================
// Archivo: MazeManager.cs
// Genera el laberinto usando un ARRAY 2D
// Demuestra gestión de datos en memoria
// ==========================================================

using UnityEngine;

public class MazeManager : MonoBehaviour
{
    public GameObject paredPrefab;
    public GameObject salidaPrefab;

    int[,] laberinto =
    {
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,2},
    {1,0,0,0,0,0,1,0,0,0,0,0,1,0,0,0,0,0,0,0,2},
    {1,0,1,1,1,0,1,0,1,0,1,0,1,0,1,1,1,1,1,0,1},0
    {1,0,1,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,1,0,1},
    {1,0,1,0,1,1,1,1,1,0,1,1,1,0,1,0,1,0,1,0,1},0
    {1,0,1,0,0,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0,1},0
    {1,0,1,1,1,1,1,0,1,1,1,0,1,1,1,1,1,1,1,0,1},0
    {1,1,1,1,1,0,1,1,1,0,1,1,1,1,1,1,1,0,1,1,1},
    {1,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0,0,0,0,0,1},
    {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
    };


    void Start()
    {
        GenerarLaberinto();
    }

    void GenerarLaberinto()
    {
        for (int y = 0; y < laberinto.GetLength(0); y++)
        {
            for (int x = 0; x < laberinto.GetLength(1); x++)
            {
                if (laberinto[y, x] == 1)
                {
                    Instantiate(paredPrefab, new Vector3(x, -y, 0), Quaternion.identity);
                }

                if (laberinto[y, x] == 2)
                {
                    Instantiate(salidaPrefab, new Vector3(x, -y, 0), Quaternion.identity);
                }
            }
        }
    }
}
