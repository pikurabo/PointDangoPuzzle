using UnityEditor.Search;
using UnityEngine;

public class BlockViewGenerator : MonoBehaviour
{
    [SerializeField] GameObject block;

    [SerializeField] BlockViewMove blockViewMove;

    public void Generator(Vector2 generationPosition, (int x, int y)[] movingCells)
    {
        if (generationPosition == null) return;
        if (movingCells == null) return;
        int counte = 0;
        Color color = new Color(Random.value, Random.value, Random.value, 1f);
        for (int i = 0; i < movingCells.Length; i++)
        {
            counte++;
            Vector3 pos = new Vector3(generationPosition.x + movingCells[i].x, generationPosition.y - movingCells[i].y, 0);
            GameObject go = Instantiate(block, pos, Quaternion.identity);

            if (go.TryGetComponent(out SpriteRenderer sr))
            {
                sr.color = color;
            }

            blockViewMove.AddBlocklist(go);
        }
    }
}
