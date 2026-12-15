using UnityEngine;

public class GameManager: MonoBehaviour
{
    [SerializeField] private int vertical;//縦
    [SerializeField] private int horizontal;//横
    [SerializeField] private float cellSize = 1;//マスの長さ
    float halfCellSize;
    [SerializeField] private Vector2 centerCoordinates = Vector2.zero;//盤面の中心の長さ
    private Vector2 lowerLeftCoordinate;

    [SerializeField] private Input input;
    [SerializeField] private BoardViewGenerator boardViewGenerator;

    private Board board;
    private BlockGeneration blockGeneration;

    private (int x, int y)[] movingCells;

    private float fallInterval = 1f;
    private float fallTimer = 0f;

    private int fallDistance = 1;
    private int translationDistance = 1;

    private void Start()
    {
        lowerLeftCoordinate = centerCoordinates - new Vector2(horizontal / 2, vertical / 2);
        halfCellSize = cellSize / 2;

        board = new Board(vertical, horizontal);
        blockGeneration = new BlockGeneration(vertical,horizontal);

        input.OnHorizontalInput += Input;

        boardViewGenerator.Generator(lowerLeftCoordinate, vertical, horizontal, halfCellSize);

        movingCells = blockGeneration.Generation(horizontal / 2,0);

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
