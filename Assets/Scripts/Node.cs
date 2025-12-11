using UnityEngine;
using System.Collections.Generic;
public class Node : MonoBehaviour
{
    public LayerMask obstacleLayer;
    public List<Vector2> avaibleDirections { get; private set; }

    private void Start()
    {
        this.avaibleDirections = new List<Vector2>();
        ChechDriection(Vector2.up);
        ChechDriection(Vector2.down);
        ChechDriection(Vector2.left);
        ChechDriection(Vector2.right);
    }

    private void ChechDriection(Vector2 dir)
    {
        RaycastHit2D hit = Physics2D.BoxCast(this.transform.position, Vector2.one * 0.5f, 0.0f, dir, 1.0f, this.obstacleLayer);
        if(hit.collider == null)
        {
           
            this.avaibleDirections.Add(dir);
        }
    }
}
