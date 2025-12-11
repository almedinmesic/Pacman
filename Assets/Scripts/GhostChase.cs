using UnityEngine;

public class GhostChase : GhostBehaviour
{
    
    private void OnDisable()
    {
        this.ghost.scater.Enable();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Node node = other.GetComponent<Node>();
        if(node != null && this.enabled && !this.ghost.frighten.enabled)
        {
            Vector2 dir = Vector2.zero;
            float minDistance= float.MaxValue;

            foreach(Vector2 availabeDir in node.avaibleDirections)
            {
                Vector3 newPosition = this.transform.position + new Vector3(availabeDir.x, availabeDir.y, 0.0f);
                float distance = (this.ghost.target.position - newPosition).sqrMagnitude;
                if(distance < minDistance)
                {
                    dir = availabeDir;
                    minDistance = distance;
                }
            }
            this.ghost.movement.SetDirection(dir);
        }
        
    }
}
