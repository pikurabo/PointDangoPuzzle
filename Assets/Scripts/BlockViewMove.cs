using System.Collections.Generic;
using UnityEngine;

public class BlockViewMove : MonoBehaviour
{
    List<GameObject> blocklist = new List<GameObject>();

    public void Move(int value)
    {
        for (int i = 0; i < blocklist.Count; i++)
        {
            blocklist[i].transform.position += new Vector3(value, 0, 0);
        }
    }

    public void BlockFall(int value)
    {
        for (int i = 0; i < blocklist.Count; i++)
        {
            blocklist[i].transform.position -= new Vector3(0, value, 0);
        }
    }

    public void AddBlocklist(GameObject gameObject)
    {
        if (gameObject == null) return;

        blocklist.Add(gameObject);
    }

    public void ClearBlocklist()
    {
        blocklist.Clear();
    }
}
