using UnityEngine;

public class Elevation_Exit : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;


    private void ONTriggerEnter2D(Collider2D collison)
    {
        if (collison.CompareTag("Player"))
        {
            foreach (Collider2D mountain in mountainColliders)
            {
                mountain.enabled = true;
            }
            foreach (Collider2D boundary in boundaryColliders)
            {
                boundary.enabled = false;
            }
            collison.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;

        }

    }
}
