using System.Collections.Generic;
using UnityEngine;

public class HamiltonPath : MonoBehaviour
{
    public static List<Vector2Int> Snake(int width, int height)
    {
        var path = new List<Vector2Int>(width * height);

        for (int y = 0; y < height; y++)
        {
            if (y % 2 == 0) // зліва направо
                for (int x = 0; x < width; x++)
                    path.Add(new Vector2Int(x, y));
            else // справа наліво
                for (int x = width - 1; x >= 0; x--)
                    path.Add(new Vector2Int(x, y));
        }

        return path;
    }
}
