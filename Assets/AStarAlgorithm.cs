using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AStarAlgorithm
{
    public SquareData start;
    public SquareData target;
    public List<SquareData> grid = new List<SquareData>();
    public List<SquareData> open = new List<SquareData>();
    public List<SquareData> closed = new List<SquareData>();

    private SquareData current;

    public float coroutineTime;

    public IEnumerator Solve()
    {
        while (open.Count > 0)
        {
            yield return new WaitForSeconds(coroutineTime);
            current = open[0];

            for (int i = 0;  i < open.Count; i++)
            {
                if (open[i].f_cost < current.f_cost || open[i].f_cost == current.f_cost && open[i].h_cost < current.h_cost) //Calculate lowest f cost
                {
                    current = open[i];
                }
            }

            current.Current();

            open.Remove(current);
            closed.Add(current);

            if (current.target)
            {
                current.TargetFound();
                Retrace(start, target);
                yield break;
                //return;
            }

            foreach (SquareData neighbour in GetNeighbours(current))
            {
                if (neighbour.wall || closed.Contains(neighbour))
                {
                    continue;
                }

                float movementCost = current.g_cost + GetDistance(current, neighbour);

                if (movementCost < neighbour.g_cost || !open.Contains(neighbour))
                {
                    neighbour.g_cost = movementCost;
                    neighbour.h_cost = GetDistance(neighbour, target);
                    neighbour.f_cost = neighbour.g_cost + neighbour.h_cost;
                    neighbour.parent = current;
                    neighbour.UpdateValues();
                    if (!open.Contains(neighbour))
                        open.Add(neighbour);
                }
            }
        }
    }

    void Retrace(SquareData start, SquareData target)
    {
        List<SquareData> path = new List<SquareData>();
        SquareData current = target;

        while (current != start && current != null)
        {
            path.Add(current);
            current.Path();
            current = current.parent;
        }

        path.Reverse();
    }

    private List<SquareData> GetNeighbours(SquareData data)
    {
        List<SquareData> neighbours = new List<SquareData>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                float checkX = data.xCoord + x;
                float checkY = data.yCoord + y;

                foreach (SquareData squareData in grid)
                {
                    if (!squareData.wall && squareData.xCoord == checkX && squareData.yCoord == checkY)
                    {
                        neighbours.Add(squareData);
                        squareData.Neighbour();
                    }
                }
            }
        }

        return neighbours;
    }

    private float GetDistance(SquareData data1, SquareData data2)
    {
        float distanceX = MathF.Abs(data1.xCoord - data2.xCoord);
        float distanceY = MathF.Abs(data1.yCoord - data2.yCoord);

        if (distanceX > distanceY)
            return 14f * distanceY + 10f * (distanceX - distanceY);
        return 14f * distanceX + 10f * (distanceY - distanceX);
    }
}
