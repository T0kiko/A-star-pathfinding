using TMPro;
using UnityEngine;

public class SquareData : MonoBehaviour
{
    public float xCoord;
    public float yCoord;

    public bool start;
    public bool target;
    public bool wall;

    public float f_cost;
    public float g_cost;
    public float h_cost;

    public TMP_Text cost;

    public SquareData parent;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetStart()
    {
        if (!target && !wall)
        {
            start = true;
            target = false;
            wall = false;
            spriteRenderer.color = Color.dodgerBlue;
        }
    }

    public void SetTarget()
    {
        if (!start && !wall)
        {
            target = true;
            wall = false;
            start = false;
            spriteRenderer.color = Color.darkCyan;
        }
    }

    public void SetWall()
    {
        if (!target && !start)
        {
            wall = true;
            start = false;
            target = false;
            spriteRenderer.color = Color.black;
        }
    }

    public void Neighbour()
    {
        spriteRenderer.color = Color.purple;
        cost.gameObject.SetActive(true);
    }

    public void Current()
    {
        spriteRenderer.color = Color.yellow;
        cost.gameObject.SetActive(true);
    }

    public void TargetFound()
    {
        spriteRenderer.color = Color.salmon;
    }

    public void Path()
    {
        spriteRenderer.color = Color.blue;
        cost.gameObject.SetActive(true);
    }

    public void UpdateValues()
    {
        cost.text = $"G: { g_cost.ToString()} " +
            $"H: {h_cost.ToString()}\n" +
            $"F: {f_cost.ToString()}";
    }

    public void ResetColors()
    {
        if (!wall && !start && !target)
        {
            spriteRenderer.color = Color.white;
            cost.text = "";
        }
    }

    public void ResetEverything()
    {
        f_cost = 0;
        h_cost = 0;
        g_cost = 0;
        parent = null;
        start = false;
        target = false;
        wall = false;
        cost.text = "";
        cost.gameObject.SetActive(false);
        spriteRenderer.color = Color.white;
    }
}
