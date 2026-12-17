using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager: MonoBehaviour
{
    [SerializeField] private int vertical;//縦
    [SerializeField] private int horizontal;//横
    private int horizontalHalf;
    [SerializeField] private float cellSize = 1;//マスの長さ
    float halfCellSize;
    [SerializeField] private Vector2 centerCoordinates = Vector2.zero;//盤面の中心の長さ
    private Vector2 lowerLeftCoordinate;
    private Vector2 generationPosition;

    [SerializeField] private Input input;
    [SerializeField] private BoardViewGenerator boardViewGenerator;
    [SerializeField] private BlockViewGenerator blockViewGenerator;
    [SerializeField] private BlockViewMove blockViewMove; 

    [SerializeField] private TextMeshProUGUI text;

    private Board board;
    private BlockGeneration blockGeneration;

    private (int x, int y)[] movingCells;
    private (int x, int y)[] destination;

    private float fallInterval = 1f;
    private float fallTimer = 0f;

    private int fallDistance = 1;
    private int translationDistance = 1;

    private void Start()
    {
        horizontalHalf = horizontal / 2;

        lowerLeftCoordinate = centerCoordinates - new Vector2(horizontalHalf, vertical / 2);
        halfCellSize = cellSize / 2;

        board = new Board(vertical, horizontal);
        blockGeneration = new BlockGeneration(vertical,horizontal);

        input.OnHorizontalInput += Input;

        boardViewGenerator.Generator(lowerLeftCoordinate, vertical, horizontal, halfCellSize);

        movingCells = blockGeneration.Generation(horizontalHalf, 0);

        destination = new (int x, int y)[movingCells.Length];

        blockViewGenerator.Generator(lowerLeftCoordinate + new Vector2(halfCellSize, vertical - halfCellSize), movingCells);

        for (int i = 0; i < movingCells.Length; i++)
        {
            int x = movingCells[i].x;
            int y = movingCells[i].y;

            text.text += $"X:{x},Y:{y}," +
                $"boardX:{board.GetCurrentSquare(x, y)},boardY:{board.GetCurrentSquare(x, y)}\n";
        }

        text.text += "\n";

        if (movingCells == null)
        {
            Debug.Log("範囲外");
            return;
        }
    }

    private void Update()
    {
        if (movingCells == null)
        {
            fallTimer = 0;
            return;
        }
        fallTimer += Time.deltaTime;
        if (fallTimer >= fallInterval)
        {
            fallTimer = 0f;
            BlockFall();
        }
    }

    public void Input(int value)
    {
        if (movingCells == null) return;
        if (value == 0) return;
        if (value > 1 && value < -1) return;

        int distanceTraveled = (translationDistance * value);

        for (int i = 0; i < movingCells.Length; i++)
        {
            destination[i] = (movingCells[i].x + distanceTraveled, movingCells[i].y);

            if (destination[i].x >= horizontal || destination[i].x < 0 ||
                board.GetCurrentSquare(destination[i].x, destination[i].y) != 0)
            {
                return;
            }
        }

        Array.Copy(destination, movingCells, destination.Length);

        for (int i = 0; i < movingCells.Length; i++)
        {
            int x = movingCells[i].x;
            int y = movingCells[i].y;

            text.text += $"X:{x},Y:{y}," +
                $"boardX:{board.GetCurrentSquare(x, y)},boardY:{board.GetCurrentSquare(x, y)}\n";
        }

        text.text += "\n";

        blockViewMove.Move(value);

        IsConfirmed();
    }

    public void BlockFall()
    {
        if (movingCells == null) return;

        (int x, int y)[] destination = movingCells;

        for (int i = 0; i < movingCells.Length; i++)
        {
            destination[i] = (destination[i].x, destination[i].y + fallDistance);

            if (destination[i].y >= vertical || destination[i].y < 0) return;
        }

        movingCells = destination;

        for (int i = 0; i < movingCells.Length; i++)
        {
            int x = movingCells[i].x;
            int y = movingCells[i].y;

            text.text += $"X:{x},Y:{y}," +
                $"boardX:{board.GetCurrentSquare(x, y)},boardY:{board.GetCurrentSquare(x,y)}\n";
        }

        text.text += "\n";

        blockViewMove.BlockFall(fallDistance);

        IsConfirmed();
    }

    public void IsConfirmed()
    {
        if (movingCells == null) return;

        for (int i = 0; i < movingCells.Length; i++)
        {
            if (movingCells[i].y == vertical - 1)
            {
                Confirmed();
                break;
            }
            if (board.GetCurrentSquare(movingCells[i].x, movingCells[i].y + 1) != 0)
            {
                Confirmed();
                break;
            }
        }
    }

    public void Confirmed()
    {
        if (movingCells == null) return;

        for (int i = 0; i < movingCells.Length; i++)
        {
            board.SetCurrentSquare(movingCells[i].x, movingCells[i].y, 1);
        }

        movingCells = null;
        blockViewMove.ClearBlocklist();

        Debug.Log("勝利確定");
    }
}
