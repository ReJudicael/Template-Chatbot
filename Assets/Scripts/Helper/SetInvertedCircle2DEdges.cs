using UnityEngine;

public class SetInvertedCircle2DEdges : MonoBehaviour
{
    [SerializeField] private EdgeCollider2D edgeCollider2D;

    [SerializeField] private int nbEdges;

    [SerializeField] private float radius;

    [ContextMenu("Set")]
    public void Set()
    {
        var points = new Vector2[nbEdges];

        for (var i = 0; i < nbEdges; ++i)
        {
            var angle = 2f * Mathf.PI * i / nbEdges;
            var x = radius * Mathf.Cos(angle);
            var y = radius * Mathf.Sin(angle);

            points[i] = new Vector2(x, y);
        }

        edgeCollider2D.points = points;
    }
}