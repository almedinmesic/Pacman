using UnityEngine;

public class Passage : MonoBehaviour
{
    public Transform connection;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Vector3 positon = other.transform.position;
        positon.x = this.connection.position.x;
        positon.y = this.connection.position.y;
        other.transform.position = positon;

    }
}
