using UnityEngine;

public class BoardViewGenerator : MonoBehaviour
{
    [SerializeField] GameObject verticalLine;
    [SerializeField] GameObject horizontalLine;

    public void Generator(Vector2 lowerLeftCoordinate, int vertical, int horizontal, float halfCellSize)
    {
        for (int i = 0; i < vertical; i++)
        {
            for (int j = 0; j <= horizontal; j++)
            {
                Vector3 pos = new Vector3(lowerLeftCoordinate.x + j, lowerLeftCoordinate.y + (i + halfCellSize), 0);
                Instantiate(verticalLine, pos, Quaternion.identity);
            }
        }

        for (int i = 0; i <= vertical; i++)
        {
            for (int j = 0; j < horizontal; j++)
            {
                Vector3 pos = new Vector3(lowerLeftCoordinate.x + (j + halfCellSize), lowerLeftCoordinate.y + i, 0);
                Instantiate(horizontalLine, pos, Quaternion.identity);
            }
        }
    }
}
