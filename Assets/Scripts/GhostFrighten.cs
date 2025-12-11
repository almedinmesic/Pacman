using UnityEngine;

public class GhostFrighten : GhostBehaviour
{
    public SpriteRenderer body;
    public SpriteRenderer eyes;
    public SpriteRenderer blue;
    public SpriteRenderer white;
    public bool eaten { get; private set; }

    public  override void Enable(float duration)
    {
        base.Enable(duration);
        this.body.enabled = false;
        this.eyes.enabled = false;
        this.blue.enabled = true;
        this.white.enabled = false;

        Invoke(nameof(Flash), duration/2.0f);
    }
    public override void Disable()
    {
        base.Disable();
        this.body.enabled = true;
        this.eyes.enabled = true;
        this.blue.enabled = false;
        this.white.enabled = false;
    }
    private void Flash()
    {
        if(!this.eaten)
        {
            this.blue.enabled = false;
            this.white.enabled = true;
        }
        
    }

    private void Eaten()
    {
        this.eaten = true;
        Vector3 pos = this.ghost.home.inside.position;
        pos.z = this.ghost.transform.position.z;
        this.transform.position = pos;

        this.ghost.home.Enable(this.duration);
        this.body.enabled = false;
        this.eyes.enabled = true;
        this.blue.enabled = false;
        this.white.enabled = false;
    }

    private void OnEnable()
    {
        this.ghost.movement.speedMultiplyer = 0.5f;
        this.eaten = false;
    }

    private void OnDisable()
    {
        this.ghost.movement.speedMultiplyer = 1.0f;
        this.eaten = false;
    }

     private void  OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            if(this.enabled)
            {
                Eaten();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Node node = other.GetComponent<Node>();
        if(node != null && this.enabled)
        {
            Vector2 dir = Vector2.zero;
            float maxDistance= float.MinValue;

            foreach(Vector2 availabeDir in node.avaibleDirections)
            {
                Vector3 newPosition = this.transform.position + new Vector3(availabeDir.x, availabeDir.y, 0.0f);
                float distance = (this.ghost.target.position - newPosition).sqrMagnitude;
                if(distance > maxDistance)
                {
                    dir = availabeDir;
                    maxDistance = distance;
                }
            }
            this.ghost.movement.SetDirection(dir);
        }
        
    }
}
