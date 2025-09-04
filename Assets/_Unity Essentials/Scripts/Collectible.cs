using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed; // Speed at which the collectible rotates
    public GameObject onCollectEffect; // Effect to instantiate when the collectible is collected

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, rotationSpeed); // Rotate the collectible around the Z-axis
    }

    // This method is called when another collider enters the trigger collider attached to the collectible
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Check if the collider belongs to the player
        {
            Destroy(gameObject); // Destroy the collectible
            Instantiate(onCollectEffect, transform.position, transform.rotation); // Instantiate the collection effect
        }
    }
}
