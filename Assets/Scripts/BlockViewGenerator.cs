using UnityEditor.Search;
using UnityEngine;

public class BlockViewGenerator : MonoBehaviour
{
    [SerializeField] GameObject block;

    public void Generator(Vector2 generationPosition, (int x, int y)[] movingCells)
    {
        if (generationPosition == null) return;
        if (movingCells == null) return;

        for (int i = 0; i < movingCells.Length; i++)
        {
            Vector3 pos = new Vector3(generationPosition.x + movingCells[i].x, generationPosition.y, 0);
            Instantiate(block, pos, Quaternion.identity);
        }
    }
}
