using Unity.VisualScripting;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Shadow"))
            collision.GetComponent<ShadowController>().Expose();
    }
}
