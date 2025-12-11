using UnityEngine;

public class Ghost : MonoBehaviour
{
    
    public int points = 200; 
    public Movement movement { get; private set; }
    public GhostHome home { get; private set; }
    public GhostChase chase { get; private set; }
    public GhostScater scater { get; private set; }
    public GhostFrighten frighten { get; private set; }
    public GhostBehaviour initBehaviour;
    public Transform target;

    private void Awake()
    {
        this.movement = GetComponent<Movement>();
        this.home = GetComponent<GhostHome>();
        this.scater = GetComponent<GhostScater>();
        this.chase = GetComponent<GhostChase>();
        this.frighten = GetComponent<GhostFrighten>();
        
    }
    private void Start()
    {
        ResetState();
    }

    public void ResetState()
    {
        this.movement.ResetState();
        this.gameObject.SetActive(true);

        this.frighten.Disable();
        this.chase.Disable();
        this.scater.Enable();
        if(this.home != this.initBehaviour)
        {
            this.home.Disable();
        }
        if(this.initBehaviour != null)
        {
            this.initBehaviour.Enable();
        }
    }

    private void  OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            if(this.frighten.enabled)
            {
                FindObjectOfType<GameManager>().GhostEaten(this);
            }
            else
            {
                FindObjectOfType<GameManager>().PacmanEaten();
            }
        }
    }
}
