using UnityEngine;

public class DartScript : MonoBehaviour
{
    float _damage;
    Vector3 _velocity;

    void Start()
    {
        Destroy(gameObject, 5);
    }

    public void Init(float damage, Vector3 velocity)
    {
        _damage = damage;
        _velocity = velocity;
    }

    public void Update()
    {
        transform.position = transform.position + _velocity * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Monster"))
        {
            collision.GetComponent<iDamage>().TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
