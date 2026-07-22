using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridGenerator
{
    public GridGenerator(GameObject[] prefabs, int width, int height, Transform transform)
    {
        gemPrefabs = prefabs;
        this.width = width;
        this.height = height;
        this.transform = transform;
    }
    private GameObject[] gemPrefabs;
    private int width, height;
    private float tileSize;
    private Vector2 gridOffset;
    private Transform transform;

    public void GenerateGrid(float gridScreenRatio, GameObject tilePrefab)
    {
        Camera cam = Camera.main;
        float worldHeight = 2f * cam.orthographicSize * gridScreenRatio;
        float worldWidth = worldHeight * cam.aspect;

        tileSize = Mathf.Min(worldWidth / width, worldHeight / height);
        gridOffset = new Vector2(-(width - 1) * tileSize / 2f, -(height - 1) * tileSize / 2f);

        Vector2 spriteSize = tilePrefab.GetComponent<SpriteRenderer>().sprite.bounds.size;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 pos = GetWorldPosition(x, y);
                GameObject tile = GameObject.Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                //tile.transform.localScale = Vector3.one * tileSize;
                float scaleX = tileSize / spriteSize.x;
                float scaleY = tileSize / spriteSize.y;
                float scale = Mathf.Min(scaleX, scaleY);

                tile.transform.localScale = new Vector3(scale, scale, 1);
            }
        }
    }

    public Gem SpawnGemAt(int x, int y)
    {

        int typeIndex = UnityEngine.Random.Range(0, gemPrefabs.Length);
        GameObject prefab = gemPrefabs[typeIndex];

        Vector2 spawnPos = GetWorldPosition(x, height + 2);
        GameObject gemObj = GameObject.Instantiate(prefab, spawnPos, Quaternion.identity, transform);

        Gem gem = gemObj.GetComponent<Gem>();

        gem.SetGridPosition(x, y);
        gem.SetTargetPosition(GetWorldPosition(x, y));

        SpriteRenderer sr = gemObj.GetComponent<SpriteRenderer>();
        Vector2 spriteSize = sr.sprite.bounds.size;
        float scaleX = tileSize / spriteSize.x;
        float scaleY = tileSize / spriteSize.y;
        float scale = Mathf.Min(scaleX, scaleY);
        gemObj.transform.localScale = new Vector3(scale, scale, 1);

        return gem;
    }

    public Gem[,] UndoLastMove(GridSnapshot lastState)
    {

        foreach (Transform child in transform)
        {
            if (!child.CompareTag("Tile"))
                GameObject.Destroy(child.gameObject);
        }

        Gem[,] gemGrid = new Gem[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameObject prefab = gemPrefabs[(int)lastState.types[x, y]];
                Vector2 spawnPos = GetWorldPosition(x, y);
                GameObject gemObj = GameObject.Instantiate(prefab, spawnPos, Quaternion.identity, transform);

                Gem gem = gemObj.GetComponent<Gem>();
                gem.SetGridPosition(x, y);
                gem.SetTargetPosition(spawnPos);

                SpriteRenderer sr = gemObj.GetComponent<SpriteRenderer>();
                Vector2 spriteSize = sr.sprite.bounds.size;
                float scale = Mathf.Min(tileSize / spriteSize.x, tileSize / spriteSize.y);
                gemObj.transform.localScale = new Vector3(scale, scale, 1);

                gemGrid[x, y] = gem;
            }
        }
        return gemGrid;
    }
    public void ResetGrid()
    {
        foreach (Transform child in transform)
        {
            if (!child.gameObject.CompareTag("Tile"))
            {
                GameObject.Destroy(child.gameObject);
            }
        }
    }

    public Vector2 GetWorldPosition(int x, int y)
    {
        return new Vector2(x * tileSize, y * tileSize) + gridOffset;
    }
}
