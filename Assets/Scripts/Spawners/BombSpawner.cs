using UnityEngine;

public class BombSpawner : BaseSpawner<Bomb>
{
    [SerializeField] private CubeSpawner _cubeSpawner;

    protected override void Start()
    {
        base.Start();

        if (_cubeSpawner != null)
        {
            _cubeSpawner.ObjectReturned += OnCubeReturned;
        }
    }

    private void OnDestroy()
    {
        if (_cubeSpawner != null)
        {
            _cubeSpawner.ObjectReturned -= OnCubeReturned;
        }
    }

    private void OnCubeReturned(Vector3 position)
    {
        SpawnAt(position);
    }

    protected override void SetupPosition(Bomb bomb)
    {
    }
}
