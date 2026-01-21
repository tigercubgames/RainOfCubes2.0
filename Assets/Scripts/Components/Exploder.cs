using UnityEngine;

public class Exploder : MonoBehaviour
{
    private const int MaxCollidersToCheck = 20;

    [SerializeField] private float _explosionForce = 500f;
    [SerializeField] private float _explosionRadius = 5f;

    private Collider[] _nearbyColliders;

    private void Awake()
    {
        _nearbyColliders = new Collider[MaxCollidersToCheck];
    }

    public void Explode(Vector3 position)
    {
        int colliderCount = Physics.OverlapSphereNonAlloc(position, _explosionRadius, _nearbyColliders);

        for (int i = 0; i < colliderCount; i++)
        {
            if (_nearbyColliders[i].TryGetComponent(out Rigidbody rigidbody))
            {
                rigidbody.AddExplosionForce(_explosionForce, position, _explosionRadius);
            }
        }
    }
}
