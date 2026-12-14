using UnityEngine;
using UnityEngine.UIElements;

public class BoardViewGenerator : MonoBehaviour
{
    [SerializeField] private GameObject square;
    [SerializeField] private GameObject horizontalLine;
    [SerializeField] private GameObject verticalLine;
    private Vector2 center = Vector2.zero;
    private Board board;

    private int vertical;
    private int horizontal;

    public void Initialization(Board board, Vector2 center, int vertical, int horizontal)
    {
        this.board = board;

        this.vertical = vertical;
        this.horizontal = horizontal;
        this.center = center;

        float cellWidth = 0.5f;

        Vector2 initialCoordinates = new Vector2(center.x + (horizontal / 2), center.y + (vertical / 2));

        for (int i = 0; i < vertical; i++)
        {
            for (int j = 0; j <= horizontal; j++)
            {
                Instantiate(verticalLine, new Vector3(initialCoordinates.x - j + 0.5f, initialCoordinates.y - i, 0), Quaternion.identity);
            }
        }

        for (int i = 0; i <= vertical; i++)
        {
            for (int j = 0; j < horizontal; j++)
            {
                Instantiate(horizontalLine, new Vector3(initialCoordinates.x - j, initialCoordinates.y - i + 0.5f, 0), Quaternion.identity);
            }
        }
    }
}
