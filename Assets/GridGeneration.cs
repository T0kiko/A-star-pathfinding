using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GridGeneration : MonoBehaviour
{
    public GameObject gridSquarePrefab;

    [Header("Grid size")]
    public int xAmount;
    public int yAmount;

    [Header("Wall amount")]
    public int wallChance;
    public bool generateMaze;

    public TMP_InputField xField;
    public TMP_InputField yField;
    public TMP_InputField wallField;
    public Toggle mazeToggle;

    public float squareSize;

    public List<SquareData> gridData;
    public SquareData[,] gridArray;

    public SquareData startSquare;
    public SquareData targetSquare;

    Keyboard keyboard;
    Mouse mouse;

    public float coroutineTime;

    public AStarAlgorithm aStarAlgorithm;
    private Camera mainCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyboard = Keyboard.current; mouse = Mouse.current;
        mainCam = Camera.main;

        aStarAlgorithm = new AStarAlgorithm();

        GenerateGrid();
    }

    void GenerateGrid()
    {
        float squareSizeOffset = squareSize + 0.1f; // Add a bit offset so there would be a visible gap to distinguish every square from each other

        for (int i = 0; i < gridData.Count; i++)
        {
            if (gridData[i] != null)
            {
                Destroy(gridData[i].gameObject);
            }
        }
        gridData.Clear();
        startSquare = null;
        targetSquare = null;

        gridArray = new SquareData[xAmount, yAmount];

        for (int x = 0; x < xAmount; x++)
        {
            for (int y = 0; y < yAmount; y++)
            {
                GameObject newSquare = Instantiate(gridSquarePrefab);
                newSquare.transform.position = new Vector3(x * squareSizeOffset, y * squareSizeOffset, 0);
                newSquare.transform.parent = transform;

                SquareData squareData = newSquare.GetComponent<SquareData>();
                if (squareData == null)
                {
                    squareData = newSquare.AddComponent<SquareData>();
                }

                gridArray[x, y] = squareData;
                gridData.Add(squareData);
                squareData.xCoord = x;
                squareData.yCoord = y;
                //SquareData squareData;

                //if (newSquare.GetComponent<SquareData>())
                //{
                //    squareData = newSquare.GetComponent<SquareData>();
                //}
                //else
                //{
                //    squareData = newSquare.AddComponent<SquareData>();
                //}

                //gridArray[x, y] = squareData;
                //gridData.Add(newSquare.GetComponent<SquareData>());
                //squareData.xCoord = x; squareData.yCoord = y;

                //if (!squareData.wall && !squareData.start && !squareData.target && Random.Range(0, wallChance) == 1)
                //{
                //    squareData.SetWall();
                //}
            }
        }
        ApplyWallsOrMaze();
        FitCameraToGrid();
    }

    private void Update()
    {
        if (keyboard == null || mouse == null) return;
        bool shiftDown = keyboard.shiftKey.isPressed;

        if (!shiftDown && keyboard.rKey.wasPressedThisFrame)
        {
            ResetEverything();
        }

        if (keyboard.sKey.wasPressedThisFrame)
        {
            Solve();
        }

        bool leftClicked = mouse.leftButton.wasPressedThisFrame;
        bool rightClicked = mouse.rightButton.wasPressedThisFrame;
        bool leftHeld = mouse.leftButton.isPressed;
        bool rightHeld = mouse.rightButton.isPressed;

        if ((leftClicked || rightClicked || leftHeld || rightHeld) && TryGetSquareUnderMouse(out SquareData clickedSquare, strictSquareBounds: true))
        {
            if (!shiftDown && leftClicked)
            {
                if (!startSquare)
                {
                    startSquare = clickedSquare;
                    startSquare.SetStart();
                }
                else if (!clickedSquare.target)
                {
                    startSquare.ResetEverything();
                    startSquare = clickedSquare;
                    startSquare.SetStart();
                }
                else
                {
                    targetSquare.ResetEverything();
                    targetSquare = null;
                    startSquare.ResetEverything();
                    startSquare = clickedSquare;
                    startSquare.SetStart();
                }
            }
            else if (!shiftDown && rightClicked)
            {
                if (!targetSquare)
                {
                    targetSquare = clickedSquare;
                    targetSquare.SetTarget();
                }
                else if (!clickedSquare.start)
                {
                    targetSquare.ResetEverything();
                    targetSquare = clickedSquare;
                    targetSquare.SetTarget();
                }
                else
                {
                    startSquare.ResetEverything();
                    startSquare = null;
                    targetSquare.ResetEverything();
                    targetSquare = clickedSquare;
                    targetSquare.SetTarget();
                }
            }
            else if (shiftDown && leftHeld)
            {
                clickedSquare.SetWall();
            }
            else if (shiftDown && rightHeld)
            {

                if (clickedSquare.target)
                {
                    targetSquare.ResetEverything();
                    targetSquare = null;
                }
                else if (clickedSquare.start)
                {
                    startSquare.ResetEverything();
                    startSquare = null;
                }

                clickedSquare?.ResetEverything();
            }
        }

        if (keyboard.gKey.wasPressedThisFrame)
        {
            ReadInputValues();
            GenerateGrid();
        }
    }

    private bool TryGetSquareUnderMouse(out SquareData square, bool strictSquareBounds = false)
    {
        square = null;
        if (mainCam == null || mouse == null || gridArray == null || xAmount <= 0 || yAmount <= 0)
            return false;

        float step = squareSize + 0.1f;
        Vector2 screenPos = mouse.position.ReadValue();

        // Distance from camera to z = 0 plane
        float zDistance = Mathf.Abs(mainCam.transform.position.z);
        Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDistance));

        Vector3 relativePos = worldPos - transform.position;

        int x = Mathf.RoundToInt(relativePos.x / step);
        int y = Mathf.RoundToInt(relativePos.y / step);

        if (x < 0 || x >= xAmount || y < 0 || y >= yAmount)
            return false;

        if (strictSquareBounds)
        {
            float centerX = x * step;
            float centerY = y * step;
            float halfExtent = squareSize * 0.5f;

            if (Mathf.Abs(relativePos.x - centerX) > halfExtent ||
                Mathf.Abs(relativePos.y - centerY) > halfExtent)
            {
                return false;
            }
        }

        square = gridArray[x, y];
        return square != null;
    }

    public void ReadInputValues()
    {
        if (int.TryParse(xField.text, out int value))
        {
            xAmount = value;
        }
        if (int.TryParse(yField.text, out int value_y))
        {
            yAmount = value_y;
        }
        if (int.TryParse(wallField.text, out int value_wall))
        {
            wallChance = value_wall;
        }
    }

    public void ResetEverything()
    {
        for (int i = 0; i < gridData.Count; i++)
        {
            gridData[i].ResetEverything();
        }

        ReadInputValues();

        if (mazeToggle != null)
        {
            generateMaze = mazeToggle.isOn;
        }

        startSquare = null;
        targetSquare = null;

        ApplyWallsOrMaze();

        //foreach (var squareData in gridData)
        //{
        //    if (!squareData.wall && !squareData.start && !squareData.target && Random.Range(0, wallChance) == 1)
        //    {
        //        squareData.SetWall();
        //    }
        //}
    }

    public void Solve()
    {
        if (startSquare && targetSquare)
        {
            foreach (SquareData square in gridData)
            {
                square.g_cost = 0;
                square.h_cost = 0;
                square.f_cost = 0;
                square.parent = null;

                square.ResetColors();
            }

            aStarAlgorithm.open.Clear();
            aStarAlgorithm.closed.Clear();
            aStarAlgorithm.open.Add(startSquare);
            aStarAlgorithm.target = targetSquare;
            aStarAlgorithm.start = startSquare;
            aStarAlgorithm.grid = gridData;
            StartCoroutine(aStarAlgorithm.Solve());
            //aStarAlgorithm.Solve();
        }
    }

    // FitCameraToGrid is made with the help of AI, unrelated to the AStarAlgorithm and makes it easier to see the whole grid if the size is changed
    private void FitCameraToGrid(float padding = 1.15f)
    {
        Camera cam = mainCam;
        if (cam == null || !cam.orthographic || xAmount <= 0 || yAmount <= 0)
            return;

        float step = squareSize + 0.1f;

        float gridWidth = (xAmount - 1) * step + squareSize;
        float gridHeight = (yAmount - 1) * step + squareSize;

        float centerX = ((xAmount - 1) * step) * 0.5f;
        float centerY = ((yAmount - 1) * step) * 0.5f;

        cam.transform.position = new Vector3(centerX, centerY, cam.transform.position.z);

        float verticalSize = gridHeight * 0.5f;
        float horizontalSize = (gridWidth * 0.5f) / cam.aspect;

        cam.orthographicSize = Mathf.Max(verticalSize, horizontalSize) * padding;
    }

    // Made with AI, unrelated the algorithm in the way that this was made later to allow random maze to be generated.
    private void ApplyWallsOrMaze()
    {
        if (xAmount <= 0 || yAmount <= 0) return;

        if (generateMaze)
        {
            CarveMaze();
        }
        else
        {
            foreach (var squareData in gridData)
            {
                squareData.ResetEverything();
                if (!squareData.start && !squareData.target && wallChance > 0 && Random.Range(0, wallChance) == 1)
                {
                    squareData.SetWall();
                }
            }
        }
    }

    // CarveMaze is made with AI, unrelated to the algorithm other than to visualise it with a maze for fun.
    private void CarveMaze()
    {
        // Fill entire grid with walls first
        for (int x = 0; x < xAmount; x++)
        {
            for (int y = 0; y < yAmount; y++)
            {
                gridArray[x, y].ResetEverything();
                gridArray[x, y].SetWall();
            }
        }

        // Odd coordinates work best so walls stay as 1-cell dividers between corridors
        int startX = 0;
        int startY = 0;
        if (xAmount >= 3) startX = Mathf.Min(1, xAmount - 1);
        if (yAmount >= 3) startY = Mathf.Min(1, yAmount - 1);

        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        gridArray[startX, startY].ResetEverything();
        stack.Push(new Vector2Int(startX, startY));

        Vector2Int[] dirs =
        {
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0)
        };

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            List<Vector2Int> unvisitedNeighbors = new List<Vector2Int>();

            foreach (var dir in dirs)
            {
                int nx = current.x + dir.x * 2;
                int ny = current.y + dir.y * 2;

                if (nx >= 0 && nx < xAmount && ny >= 0 && ny < yAmount && gridArray[nx, ny].wall)
                {
                    unvisitedNeighbors.Add(new Vector2Int(nx, ny));
                }
            }

            if (unvisitedNeighbors.Count > 0)
            {
                Vector2Int chosen = unvisitedNeighbors[Random.Range(0, unvisitedNeighbors.Count)];

                // Carve wall between current and chosen
                int midX = (current.x + chosen.x) / 2;
                int midY = (current.y + chosen.y) / 2;
                gridArray[midX, midY].ResetEverything();

                // Carve chosen cell
                gridArray[chosen.x, chosen.y].ResetEverything();
                stack.Push(chosen);
            }
            else
            {
                stack.Pop();
            }
        }
    }
}
