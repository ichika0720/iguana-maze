using UnityEngine;
using System.Collections.Generic;

public class BugSpawner : MonoBehaviour
{
    public MazeGenerator maze;

    [Header("Bug Prefabs")]
    public GameObject normalBugPrefab;
    public GameObject navBugPrefab;

    [Header("Spawn Settings")]
    public int spawnCount = 10;

    [Header("Raycast Settings")]
    public float rayStartHeight = 5f;
    public float rayDistance = 10f;

    [Header("Check Settings")]
    public float bugCheckRadius = 0.3f;

    void Start()
    {
        SpawnBugs();
    }

    void SpawnBugs()
    {
        if (maze == null || normalBugPrefab == null) return;

        // --- 床セル収集 ---
        List<Vector2Int> floorCells = new List<Vector2Int>();

        for (int x = 0; x < maze.width; x++)
        {
            for (int z = 0; z < maze.height; z++)
            {
                if (maze.map[x, z] == 0)
                    floorCells.Add(new Vector2Int(x, z));
            }
        }

        if (floorCells.Count == 0) return;

        int floorMask = LayerMask.GetMask("Floor");
        int wallMask  = LayerMask.GetMask("Wall");
        int bugMask   = LayerMask.GetMask("Bug");

        // ---------- NavBug（1体だけ） ----------
        if (navBugPrefab != null)
        {
            TrySpawn(navBugPrefab, floorCells, floorMask, wallMask, bugMask);
        }

        // ---------- 通常Bug ----------
        int spawned = 0;

        while (spawned < spawnCount && floorCells.Count > 0)
        {
            if (TrySpawn(normalBugPrefab, floorCells, floorMask, wallMask, bugMask))
                spawned++;
        }
    }

    bool TrySpawn(
        GameObject prefab,
        List<Vector2Int> cells,
        int floorMask,
        int wallMask,
        int bugMask
    )
    {
        if (cells.Count == 0) return false;

        int index = Random.Range(0, cells.Count);
        Vector2Int cell = cells[index];

        // このセルは「一度使ったら二度と使わない」
        cells.RemoveAt(index);

        Vector3 basePos = maze.CellToWorld(cell.x, cell.y);
        Vector3 rayStart = basePos + Vector3.up * rayStartHeight;

        if (!Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, rayDistance, floorMask))
            return false;

        float height = 0.25f;
        Collider col = prefab.GetComponent<Collider>();
        if (col != null)
            height = col.bounds.extents.y;

        Vector3 spawnPos = hit.point + Vector3.up * height;

        // 壁チェック
        if (Physics.CheckSphere(spawnPos, bugCheckRadius, wallMask))
            return false;

        // Bug重なりチェック
        if (Physics.CheckSphere(spawnPos, bugCheckRadius, bugMask))
            return false;

        Instantiate(prefab, spawnPos, Quaternion.identity);
        return true;
    }
}