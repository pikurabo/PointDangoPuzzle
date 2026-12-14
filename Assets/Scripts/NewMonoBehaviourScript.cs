using UnityEngine;
using TMPro;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private int vertical;//縦
    [SerializeField] private int horizontal;//横

    [SerializeField] Input input;

    private Board board;
    private BlockGeneration blockGeneration;

    private (int x, int y)[] movingCells;

    private void Start()
    {
        board = new Board(vertical, horizontal);
        blockGeneration = new BlockGeneration(vertical,horizontal);

        input.OnHorizontalInput += Input;

        movingCells = blockGeneration.Generation(horizontal / 2,0);

        if (movingCells == null)
        {
            Debug.Log("範囲外");
            return;
        }
    }

    public void Input(int value)
    {
        if (value == 0) return;

        (int x, int y)[] destination = movingCells;

        for (int i = 0; i < movingCells.Length; i++)
        {
            destination[i] = (destination[i].x + value, destination[i].y);

            if (destination[i].x >= horizontal || destination[i].x < 0) return;
        }

        movingCells = destination;
    }
}
