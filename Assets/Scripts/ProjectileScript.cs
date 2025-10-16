using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    [SerializeField] string _targetTag;
    [SerializeField] float _lifeTime;
    float _damage;
    Vector3 _velocity;

    void Start()
    {
        Destroy(gameObject, _lifeTime);
    }

    public void Init(float damage, Vector3 velocity, float speed)
    {
        transform.rotation = Quaternion.LookRotation(transform.forward, velocity);
        _damage = damage;
        _velocity = velocity * speed;
    }

    public void Update()
    {
        transform.position = transform.position + _velocity * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(_targetTag))
        {
            collision.GetComponent<iDamage>().TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
