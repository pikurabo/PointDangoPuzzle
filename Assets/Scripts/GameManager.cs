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

    private Board board;
    private BlockGeneration blockGeneration;

    private (int x, int y)[] movingCells;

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
        
        blockViewGenerator.Generator(lowerLeftCoordinate + new Vector2(cellSize / 2, vertical), movingCells);

        if (movingCells == null)
        {
            Debug.Log("範囲外");
            return;
        }
    }

    private void Update()
    {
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

        (int x, int y)[] destination = movingCells;

        int distanceTraveled = (translationDistance * value);

        for (int i = 0; i < movingCells.Length; i++)
        {
            destination[i] = (destination[i].x + distanceTraveled, destination[i].y);

            if (destination[i].x >= horizontal || destination[i].x < 0) return;
        }

        movingCells = destination;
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
    }
}
