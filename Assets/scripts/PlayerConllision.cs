using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private void Awake()
    {
        gameManager= FindObjectOfType<GameManager>(); 
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Apple"))
        {
            Destroy(other.gameObject);
            gameManager.AddScore(1);
          
        }
        else if (other.CompareTag("trap"))
        {
            Debug.Log(" á á á ");
        }
    } 
}
