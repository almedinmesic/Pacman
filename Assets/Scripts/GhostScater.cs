using UnityEngine;


public class GhostScater : GhostBehaviour
{
    private void OnDisable()
    {
        this.ghost.chase.Enable();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Node node = other.GetComponent<Node>();
        if(node != null && this.enabled && !this.ghost.frighten.enabled)
        {
            int index = Random.Range(0, node.avaibleDirections.Count);

            if(node.avaibleDirections[index] == -this.ghost.movement.dir && node.avaibleDirections.Count > 1)
            {
                index++;
                if(index >= node.avaibleDirections.Count)
                {
                    index = 0;
                }
            }
            this.ghost.movement.SetDirection(node.avaibleDirections[index]);
        }    
    }
}
