using UnityEngine;

public class BasketController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float xMin = -4f;
    public float xMax = 4f;

    public AudioClip moveSound; 
    private AudioSource audioSource; 

    void Start()
    {
      
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        
        float h = Input.GetAxisRaw("Horizontal");

        
        if (Input.GetMouseButton(0))
        {
            Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(world.x, xMin, xMax);
            transform.position = pos;

            
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(moveSound);
            }
            return;
        }

        if (Mathf.Abs(h) > 0.01f)
        {
            Vector3 pos = transform.position;
            pos.x += h * moveSpeed * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, xMin, xMax);
            transform.position = pos;

            
            if (!audioSource.isPlaying) 
            {
                audioSource.PlayOneShot(moveSound); 
            }
        }
    }
}