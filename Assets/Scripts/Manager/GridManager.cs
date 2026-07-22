using System.Collections;
using UnityEngine;
using System.Collections.Generic;


public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    private Gem selectedGem;

    [Header("Board size")]
    public int width = 6;
    public int height = 6;
    [Range(0.1f, 1f)] public float gridScreenRatio = 0.6f;

    [Header("Prefabs")]
    public GameObject tilePrefab;
    public GameObject[] gemPrefabs;

    private Gem[,] gemGrid;

    private GridSnapshot lastState;
    private int currentMoves;
    private GridGenerator gridGenerator;
    private MatchChecker matchChecker;


    private List<IGameObserver> observers = new List<IGameObserver>();


    public void RegisterObserver(IGameObserver observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
    }

    public void UnregisterObserver(IGameObserver observer)
    {
        observers.Remove(observer);
    }

    private void NotifyGemDestroyed(int points)
    {
        foreach (var observer in observers)
        {
            observer.OnGemDestroyed(points);
        }
    }

    private void NotifyMovesChange(int moves)
    {
        foreach (var observer in observers)
        {
            observer.OnMovesChange(moves);
        }
    }

    private void NotifyGameOver(bool state)
    {
        foreach (var observer in observers)
        {
            observer.OnGameOver(state);
        }
    }

    void Start()
    {
        Instance = this;
        gridGenerator = new GridGenerator(gemPrefabs, width, height, transform);
        matchChecker = new MatchChecker(width, height);
        GenerateGrid();
        StartCoroutine(InitializeGrid());
    }

    IEnumerator InitializeGrid()
    {
        lastState = null;
        yield return StartCoroutine(SpawnGemsWithDrop());
        yield return new WaitForSeconds(0.4f);

        StartCoroutine(HandleMatches());
    }

    void GenerateGrid()
    {
        gridGenerator.GenerateGrid(gridScreenRatio, tilePrefab);
        gemGrid = new Gem[width, height];
    }

    IEnumerator SpawnGemsWithDrop()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                SpawnGemAt(x, y);
                yield return new WaitForSeconds(0.02f);
            }
        }
    }

    void SpawnGemAt(int x, int y)
    {
        if (gemGrid[x, y] != null) return;
        gemGrid[x, y] = gridGenerator.SpawnGemAt(x, y);
    }

    public void ResetGrid()
    {
        gridGenerator.ResetGrid();

        gemGrid = new Gem[width, height];
        StartCoroutine(InitializeGrid());
    }


    public void SelectGem(Gem gem)
    {
        print(gem.type);
        if (selectedGem == null)
        {
            selectedGem = gem;
            gem.Select();
        }
        else if (selectedGem == gem)
        {
            gem.Deselect();
            selectedGem = null;
        }
        else
        {
            int dx = Mathf.Abs(gem.x - selectedGem.x);
            int dy = Mathf.Abs(gem.y - selectedGem.y);

            if ((dx == 1 && dy == 0) || (dx == 0 && dy == 1))
            {
                StartCoroutine(SwapAndCheck(selectedGem, gem));
                selectedGem.Deselect();
                selectedGem = null;
            }
            else
            {
                selectedGem.Deselect();
                selectedGem = gem;
                gem.Select();
            }
        }
    }
    IEnumerator SwapAndCheck(Gem a, Gem b)
    {
        GridSnapshot preparedState = PrepareState();
        int ax = a.x;
        int ay = a.y;
        int bx = b.x;
        int by = b.y;

        gemGrid[ax, ay] = b;
        gemGrid[bx, by] = a;

        a.SetGridPosition(bx, by);
        b.SetGridPosition(ax, ay);

        a.SetTargetPosition(gridGenerator.GetWorldPosition(bx, by));
        b.SetTargetPosition(gridGenerator.GetWorldPosition(ax, ay));

        yield return new WaitForSeconds(0.25f);

        List<Gem> matches = GetAllMatches();
        if (matches.Count > 0)
        {
            lastState = preparedState;
            yield return HandleMatches();
        }
        else
        {
            gemGrid[ax, ay] = a;
            gemGrid[bx, by] = b;

            a.SetGridPosition(ax, ay);
            b.SetGridPosition(bx, by);

            a.SetTargetPosition(gridGenerator.GetWorldPosition(ax, ay));
            b.SetTargetPosition(gridGenerator.GetWorldPosition(bx, by));
        }
    }


    private List<Gem> GetAllMatches()
    {
        return matchChecker.GetAllMatches(gemGrid);
    }
    IEnumerator ClearMatches(List<Gem> matches)
    {
        foreach (Gem gem in matches)
        {
            StartCoroutine(ShrinkAndDestroy(gem));
            gemGrid[gem.x, gem.y] = null;
        }

        yield return new WaitForSeconds(0.3f);
    }
    IEnumerator ShrinkAndDestroy(Gem gem)
    {
        Vector3 startScale = gem.transform.localScale;
        float t = 0f;
        float duration = 0.25f;

        while (t < duration)
        {
            t += Time.deltaTime;
            gem.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / duration);
            yield return null;
        }

        Destroy(gem.gameObject);
        NotifyGemDestroyed(1);
    }
    IEnumerator CollapseColumns()
    {
        for (int x = 0; x < width; x++)
        {
            int emptyY = -1;

            for (int y = 0; y < height; y++)
            {
                if (gemGrid[x, y] == null && emptyY == -1)
                {
                    emptyY = y;
                }

                if (gemGrid[x, y] != null && emptyY != -1)
                {
                    Gem fallingGem = gemGrid[x, y];
                    gemGrid[x, emptyY] = fallingGem;
                    gemGrid[x, y] = null;

                    fallingGem.SetGridPosition(x, emptyY);
                    fallingGem.SetTargetPosition(gridGenerator.GetWorldPosition(x, emptyY));
                    emptyY++;
                }
            }
        }

        yield return new WaitForSeconds(0.3f);
    }

    IEnumerator RefillBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (gemGrid[x, y] == null)
                {
                    SpawnGemAt(x, y);
                    yield return new WaitForSeconds(0.01f);
                }
            }
        }

        yield return new WaitForSeconds(0.3f);
    }
    IEnumerator HandleMatches()
    {
        yield return new WaitForSeconds(0.2f);

        List<Gem> matches = GetAllMatches();

        while (matches.Count > 0)
        {
            yield return ClearMatches(matches);
            yield return CollapseColumns();
            yield return RefillBoard();

            yield return new WaitForSeconds(0.2f);
            int moves = CountAvailableMoves();
            if (moves == 0)
            {
                NotifyGameOver(true);
                print("GAME OVER");
            }
            currentMoves = moves;
            NotifyMovesChange(moves);
            yield return new WaitForSeconds(0.2f);
            matches = GetAllMatches();
        }
    }

    private int CountAvailableMoves()
    {
        return matchChecker.CountAvailableMoves(gemGrid);
    }


    private GridSnapshot PrepareState()
    {
        GridSnapshot NewState = new GridSnapshot
        {
            types = new GemType[width, height],
            moves = currentMoves
        };

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (gemGrid[x, y] != null)
                    NewState.types[x, y] = gemGrid[x, y].type;

        return NewState;
    }

    public void UndoLastMove()
    {
        if (lastState == null) return;

        gemGrid = gridGenerator.UndoLastMove(lastState);
        NotifyMovesChange(lastState.moves);
        currentMoves = lastState.moves;
        lastState = null;
    }

}

