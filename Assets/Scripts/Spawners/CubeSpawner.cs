using UnityEngine;

public class CubeSpawner : BaseSpawner<Cube>
{
    [SerializeField] private SpawnArea _spawnArea;

    protected override void Awake()
    {
        if (_spawnArea == null)
            throw new MissingComponentException($"SpawnArea is not assigned to {gameObject.name}");

        base.Awake();
    }

    protected override void SetupPosition(Cube cube)
    {
        cube.transform.position = _spawnArea.GetRandomPosition();
    }
}