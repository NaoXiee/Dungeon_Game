using UnityEngine;

public class Elevation_Entry : MonoBehaviour
{

    
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;


    private void ONTriggerEnter2D(Collider2D collison)
    {
        if (collison.CompareTag("Player"))
        {
            foreach (Collider2D mountain in mountainColliders)
            {
                mountain.enabled = false;
            }
            foreach (Collider2D boundary in boundaryColliders)
            {
                boundary.enabled = true;
            }
            collison.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 15;

        }
    }
}
