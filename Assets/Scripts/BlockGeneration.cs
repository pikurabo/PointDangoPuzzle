using NUnit.Framework.Constraints;
using System;
using System.Security.Cryptography;
using UnityEngine;

public class BlockGeneration : MonoBehaviour
{
    private (int x, int y)[] movingCells;

    int vertical;
    int horizontal;

    private (int x, int y)[][] blockType =
    {
        //new[] { (-1, 0), (0, 0), (1,0) },
        //new[] { (-1,0), (0,0), (1,0), (2,0) },
        //new[] { (-2, 0), (-1,0), (0,0), (1,0), (2,0) },
        //new[] { (-2, 0), (-1,0), (0,0), (1,0), (2,0), (3,0) },
        new[] { (-1, 0), (0, 0), (1,0), (0,1) }
    };

    public BlockGeneration(int vertical, int horizontal)
    {
        this.vertical = vertical;
        this.horizontal = horizontal;
    }

    public (int x, int y)[] Generation(int x,int y)
    {
        int value = RandomNumberGenerator.GetInt32(0, blockType.Length);

        movingCells = new (int x, int y)[blockType[value].Length];

        Array.Copy(blockType[value], movingCells, blockType[value].Length);

        int count = movingCells.Length;
        for (int i = 0; i < count; i++)
        {
            movingCells[i] = (movingCells[i].x + x, movingCells[i].y + y);

            if (movingCells[i].x >= horizontal || movingCells[i].x < 0 ||
                movingCells[i].y >= vertical || movingCells[i].y < 0)
            {
                return null;
            }
        }

        return movingCells;
    }
}
