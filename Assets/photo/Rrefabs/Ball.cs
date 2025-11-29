using UnityEngine;

public class Ball : MonoBehaviour
{
    public int scoreValue = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Basket"))
        {
            Debug.Log("🎯 Basket hit!"); 
            GameManager.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
        else if (other.CompareTag("FallZone"))
        {
            Debug.Log("💀 Fell down!");
            GameManager.Instance.MissBall();
            Destroy(gameObject);
        }
    }
}