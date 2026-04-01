using UnityEngine;
using System.Collections.Generic;

public class MazeGenerator : MonoBehaviour
{
    public int width = 12;
    public int height = 12;

    public GameObject wallCubePrefab;
    public Transform floor;
    public GameObject player;
    public GameObject goalPrefab;
    public int[,] map;

    void Start()
    {
        GenerateMaze();
        BuildMaze();

        SetStartGoal(out Vector2Int startCell, out Vector2Int goalCell);

        SpawnPlayer(startCell);
        SpawnGoal(goalCell);
    }

    void GenerateMaze()
    {
        map = new int[width, height];

        for (int x = 0; x < width; x++)
            for (int z = 0; z < height; z++)
                map[x, z] = 1;

        Dig(1, 1);
    }

    void Dig(int x, int z)
    {
        map[x, z] = 0;

        List<Vector2Int> dirs = new List<Vector2Int>()
        {
            new Vector2Int(1,0),
            new Vector2Int(-1,0),
            new Vector2Int(0,1),
            new Vector2Int(0,-1)
        };

        // シャッフル
        for (int i = 0; i < dirs.Count; i++)
        {
            int r = Random.Range(i, dirs.Count);
            (dirs[i], dirs[r]) = (dirs[r], dirs[i]);
        }

        foreach (var d in dirs)
        {
            int nx = x + d.x * 2;
            int nz = z + d.y * 2;

            if (nx <= 0 || nz <= 0 || nx >= width - 1 || nz >= height - 1)
                continue;

            if (map[x + d.x, z + d.y] == 0)
                continue;

            if (map[nx, nz] == 1)
            {
                map[x + d.x, z + d.y] = 0;
                Dig(nx, nz);
            }
        }
    }

    void BuildMaze()
    {
        Vector3 origin = floor.position;
        float offsetX = (width - 1) / 2f;
        float offsetZ = (height - 1) / 2f;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                bool isOuter = x == 0 || z == 0 || x == width - 1 || z == height - 1;

                if (isOuter || map[x, z] == 1)
                {
                    Vector3 pos = new Vector3(
                        origin.x + (x - offsetX),
                        origin.y + 0.5f,
                        origin.z + (z - offsetZ)
                    );

                    Instantiate(wallCubePrefab, pos, Quaternion.identity, transform);
                }
            }
        }
    }

    Vector2Int FindFarthest(int startX, int startZ)
    {
        Queue<Vector2Int> q = new Queue<Vector2Int>();
        q.Enqueue(new Vector2Int(startX, startZ));

        int[,] dist = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int z = 0; z < height; z++)
                dist[x, z] = -1;

        dist[startX, startZ] = 0;
        Vector2Int farthest = new Vector2Int(startX, startZ);

        Vector2Int[] dirs = {
            new Vector2Int(1,0), new Vector2Int(-1,0),
            new Vector2Int(0,1), new Vector2Int(0,-1)
        };

        while (q.Count > 0)
        {
            var cur = q.Dequeue();
            foreach (var d in dirs)
            {
                int nx = cur.x + d.x;
                int nz = cur.y + d.y;

                if (nx < 0 || nz < 0 || nx >= width || nz >= height) continue;
                if (map[nx, nz] == 1) continue;

                if (dist[nx, nz] == -1)
                {
                    dist[nx, nz] = dist[cur.x, cur.y] + 1;
                    q.Enqueue(new Vector2Int(nx, nz));

                    if (dist[nx, nz] > dist[farthest.x, farthest.y])
                        farthest = new Vector2Int(nx, nz);
                }
            }
        }

        return farthest;
    }

    void SetStartGoal(out Vector2Int start, out Vector2Int goal)
    {
        Vector2Int A = FindFarthest(1, 1);
        Vector2Int B = FindFarthest(A.x, A.y);

        start = A;
        goal = B;
    }

    void SpawnPlayer(Vector2Int cell)
    {
        Vector3 pos = CellToWorld(cell.x, cell.y);
        player.transform.position = pos + Vector3.up * 0.05f;
    }

    void SpawnGoal(Vector2Int cell)
    {
        Vector3 pos = CellToWorld(cell.x, cell.y);
        Instantiate(goalPrefab, pos + Vector3.up * 0.5f, Quaternion.identity);
    }

    public Vector3 CellToWorld(int x, int z)
    {
        return new Vector3(
            floor.position.x + (x - (width - 1) / 2f),
            0.0f,
            floor.position.z + (z - (height - 1) / 2f)
        );
    }
}