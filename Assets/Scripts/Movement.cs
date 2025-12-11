using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    public Rigidbody2D rb { get; private set; }
    public float speed = 8.0f;
    public float speedMultiplyer = 1.0f;
    public Vector2 initDir;
    public Vector2 dir {get; private set; }
    public Vector2 nextDir {get; private set; }
    public Vector3 startPos{get; private set; }
    public LayerMask obstacleLayer;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        this.startPos = this.transform.position;
    }

    private void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        this.speedMultiplyer = 1.0f;
        this.dir = this.initDir;
        this.nextDir = Vector2.zero;
        this.transform.position = this.startPos;
        this.rb.isKinematic = false;
        this.enabled = true;
    }
    private void Update()
    {
        if(this.nextDir != Vector2.zero)
        {
            SetDirection(this.nextDir);
        }
    }
    private void FixedUpdate() 
    {
          Vector2 position = this.rb.position;
          Vector2 translation = this.dir * this.speed * this.speedMultiplyer * Time.fixedDeltaTime;
          this.rb.MovePosition(position + translation); 
    }

    public void SetDirection(Vector2 direction, bool forced = false)
    {
        if(!Occupied(direction) || forced)
        {
            this.dir = direction;
            this.nextDir = Vector2.zero;
        }
        else
        {
            this.nextDir = direction;
        }
    }

    public bool Occupied(Vector2 direction)
    {
        RaycastHit2D hit = Physics2D.BoxCast(this.transform.position, Vector2.one * 0.75f, 0.0f, direction, 1.5f, this.obstacleLayer);
        return hit.collider != null;
    }
}
