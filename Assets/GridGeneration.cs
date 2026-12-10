using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GridGeneration : MonoBehaviour
{
    public GameObject gridSquarePrefab;

    public int xAmount;
    public int yAmount;

    public TMP_InputField xField;
    public TMP_InputField yField;

    public float squareSize;

    public List<SquareData> gridData;

    public SquareData startSquare;
    public SquareData targetSquare;

    Keyboard keyboard;
    Mouse mouse;

    public float coroutineTime;

    public AStarAlgorithm aStarAlgorithm;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyboard = Keyboard.current; mouse = Mouse.current;

        aStarAlgorithm = new AStarAlgorithm();

        GenerateGrid();
    }

    void GenerateGrid()
    {
        float squareSizeOffset = squareSize + 0.1f; // Add a bit offset so there would be a visible gap to distinguish every square from each other

        if (gridData.Count > 0)
        {
            foreach (var grid in gridData)
            {
                //gridData.Remove(grid);
                Destroy(grid.gameObject);
            }
            gridData.Clear();
        }

        for (int x = 0; x < xAmount; x++)
        {
            for (int y = 0; y < yAmount; y++)
            {
                GameObject newSquare = Instantiate(gridSquarePrefab);
                newSquare.transform.position = new Vector3(x * squareSizeOffset, y * squareSizeOffset, 0);
                newSquare.transform.parent = transform;

                SquareData squareData;

                if (newSquare.GetComponent<SquareData>())
                {
                    squareData = newSquare.GetComponent<SquareData>();
                }
                else
                {
                    squareData = newSquare.AddComponent<SquareData>();
                }

                gridData.Add(newSquare.GetComponent<SquareData>());
                squareData.xCoord = x; squareData.yCoord = y;

                if (!squareData.wall && !squareData.start && !squareData.target && Random.Range(0, 10) == 1)
                {
                    squareData.SetWall();
                }
            }
        }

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


        if (!shiftDown && mouse.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = mouse.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 100);

            if (hit.collider != null)
            {
                Debug.Log(hit.transform.name);
                if (hit.transform.GetComponent<SquareData>())
                {
                    if (!startSquare)
                    {
                        startSquare = hit.transform.GetComponent<SquareData>();
                        startSquare.SetStart();
                    }
                    else if (!hit.transform.GetComponent<SquareData>().target)
                    {
                        startSquare.ResetEverything();
                        startSquare = hit.transform.GetComponent<SquareData>();
                        startSquare.SetStart();
                    }
                    else
                    {
                        targetSquare.ResetEverything();
                        targetSquare = null;
                        startSquare.ResetEverything();
                        startSquare = hit.transform.GetComponent<SquareData>();
                        startSquare.SetStart();
                    }
                }
            }
        }

        if (!shiftDown && mouse.rightButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = mouse.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 100);

            if (hit.collider != null)
            {
                if (!targetSquare)
                {
                    targetSquare = hit.transform.GetComponent<SquareData>();
                    targetSquare.SetTarget();
                }
                else if (!hit.transform.GetComponent<SquareData>().start)
                {
                    targetSquare.ResetEverything();
                    targetSquare = hit.transform.GetComponent<SquareData>();
                    targetSquare.SetTarget();
                }
                else
                {
                    startSquare.ResetEverything();
                    startSquare = null;
                    targetSquare.ResetEverything();
                    targetSquare = hit.transform.GetComponent<SquareData>();
                    targetSquare.SetTarget();
                }
            }
        }

        if (shiftDown && mouse.rightButton.isPressed)
        {
            Vector2 mousePosition = mouse.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 100);

            if (hit.collider != null)
            {
                hit.transform.GetComponent<SquareData>()?.ResetEverything();

                if (hit.transform.GetComponent<SquareData>().target)
                {
                    targetSquare.ResetEverything();
                    targetSquare = null;
                }
                else if (hit.transform.GetComponent<SquareData>().start)
                {
                    startSquare.ResetEverything();
                    startSquare = null;
                }
            }
        }

        if (shiftDown && mouse.leftButton.isPressed)
        {
            Vector2 mousePosition = mouse.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 100);

            if (hit.collider != null)
            {
                hit.transform.GetComponent<SquareData>()?.SetWall();
            }
        }

        if (keyboard.gKey.wasPressedThisFrame)
        {
            ReadInputValues();
            GenerateGrid();
        }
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
    }

    public void ResetEverything()
    {
        for (int i = 0; i < gridData.Count; i++)
        {
            gridData[i].ResetEverything();
        }

        

        startSquare = null;
        targetSquare = null;

        foreach (var squareData in gridData)
        {
            if (!squareData.wall && !squareData.start && !squareData.target && Random.Range(0, 10) == 1)
            {
                squareData.SetWall();
            }
        }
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

    private void FitCameraToGrid(float padding = 1.15f)
    {
        Camera cam = Camera.main;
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
}
