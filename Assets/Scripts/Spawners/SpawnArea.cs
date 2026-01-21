using UnityEngine;

public class SpawnArea : MonoBehaviour
{
    [SerializeField] private Vector3 _size = Vector3.one;
    
    public Vector3 GetRandomPosition()
    {
        float halfSizeX = _size.x / 2f;
        float halfSizeY = _size.y / 2f;
        float halfSizeZ = _size.z / 2f;

        Vector3 localRandomPosition = new Vector3(
            Random.Range(-halfSizeX, halfSizeX),
            Random.Range(-halfSizeY, halfSizeY),
            Random.Range(-halfSizeZ, halfSizeZ)
        );

        return transform.TransformPoint(localRandomPosition);
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, _size);
    }
}
