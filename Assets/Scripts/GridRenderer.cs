using System.Collections.Generic;
using UnityEngine;

public class GridRenderer : MonoBehaviour
{
    [SerializeField] private GameObject cellPref;

    [Header("Grid Settings")]
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int cellSize = 1;
    private Vector2 origin = new Vector2(-2, -2);

    [Header("Level Generation")]
    [SerializeField] private int lineCount = 3;
    [SerializeField] private int minLineLength = 4;
    private int seed = 123;

    [Header("Gizmos")]
    private bool draw = true;
    private float dotRadius = 0.08f;

    List<Vector2Int> path;
    private List<List<Vector2Int>> lines;

    Vector3 Center(Vector2Int c)
    {
        return new Vector3(
            origin.x + (c.x + 0.5f) * cellSize,
            origin.y + (c.y + 0.5f) * cellSize,
            0
        );
    }

    public void Regenerate()
    {
        lines = GenerateLevel(width, height, lineCount, minLineLength, seed);
    }

    static List<List<Vector2Int>> GenerateLevel(int w, int h, int desiredLines, int minLen, int seed)
    {
        var rng = new System.Random(seed);

        var path = HamiltonPath.Snake(w, h);

        desiredLines = Mathf.Clamp(desiredLines, 1, path.Count / Mathf.Max(2, minLen));
        minLen = Mathf.Clamp(minLen, 2, path.Count);

        int total = path.Count;
        int remaining = total;

        var segments = new List<List<Vector2Int>>(desiredLines);

        for (int i = 0; i < desiredLines; i++)
        {
            int linesLeft = desiredLines - i;

            int minRemainingAfter = (linesLeft - 1) * minLen;

            int minCurrent = minLen;
            int maxCurrent = remaining - minRemainingAfter;

            if (maxCurrent < minCurrent) maxCurrent = minCurrent;

            int len;
            if (i == desiredLines - 1)
            {
                len = remaining;
            }
            else
            {
                len = rng.Next(minCurrent, maxCurrent + 1);
            }

            segments.Add(new List<Vector2Int>(len));
            remaining -= len;
        }
        segments.Clear();
        remaining = total;
        int index = 0;

        for (int i = 0; i < desiredLines; i++)
        {
            int linesLeft = desiredLines - i;
            int minRemainingAfter = (linesLeft - 1) * minLen;

            int minCurrent = minLen;
            int maxCurrent = remaining - minRemainingAfter;
            if (maxCurrent < minCurrent) maxCurrent = minCurrent;

            int len = (i == desiredLines - 1) ? remaining : rng.Next(minCurrent, maxCurrent + 1);

            var seg = new List<Vector2Int>(len);
            for (int k = 0; k < len; k++)
                seg.Add(path[index++]);

            segments.Add(seg);
            remaining -= len;
        }
        return segments;
    }

    void Awake()
    {
        cellPref = Resources.Load<GameObject>("CellPref");
    }

    void Start()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 spawnPos = Center(new Vector2Int(x, y));
                GameObject cell = Instantiate(cellPref, spawnPos, Quaternion.identity);
                cell.name = "Cell " + x + "," + y;
                cell.transform.SetParent(gameObject.transform);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!draw) return;
        if (lines == null) Regenerate();
        if (lines == null) return;

        for (int i = 0; i < lines.Count; i++)
        {
            var seg = lines[i];
            if (seg == null || seg.Count < 2) continue;

            Gizmos.color = Color.HSVToRGB((i * 0.17f) % 1f, 0.8f, 0.9f);

            for (int p = 0; p < seg.Count - 1; p++)
                Gizmos.DrawLine(Center(seg[p]), Center(seg[p + 1]));

            Gizmos.DrawSphere(Center(seg[0]), dotRadius);
            Gizmos.DrawSphere(Center(seg[seg.Count - 1]), dotRadius);
        }
    }
}
