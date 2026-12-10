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

    public TMP_Text f_text;
    public TMP_Text g_text;
    public TMP_Text h_text;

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
    }

    public void Current()
    {
        spriteRenderer.color = Color.yellow;
    }

    public void TargetFound()
    {
        spriteRenderer.color = Color.salmon;
    }

    public void Path()
    {
        spriteRenderer.color = Color.blue;
    }

    public void UpdateValues()
    {
        f_text.text = "F: " + f_cost.ToString();
        g_text.text = "G: " + g_cost.ToString();
        h_text.text = "H: " + h_cost.ToString();
    }

    public void ResetColors()
    {
        if (!wall && !start && !target)
        {
            spriteRenderer.color = Color.white;
            f_text.text = "";
            g_text.text = "";
            h_text.text = "";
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
        spriteRenderer.color = Color.white;
    }
}
