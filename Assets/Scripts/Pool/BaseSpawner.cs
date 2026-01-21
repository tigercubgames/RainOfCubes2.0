using System;
using UnityEngine;
using UnityEngine.Pool;

public abstract class BaseSpawner<T> : MonoBehaviour where T : PoolableObject
{
    private const int MinPoolCapacity = 1;

    [SerializeField] private T _prefab;
    [SerializeField] private float _spawnRate = 1f;
    [SerializeField] private float _startDelay = 0f;
    [SerializeField] private bool _enableAutoSpawn = true;
    [SerializeField] private int _poolCapacity = 5;
    [SerializeField] private int _poolMaxSize = 10;

    private ObjectPool<T> _pool;
    private SpawnerInfo _spawnerInfo;

    public SpawnerInfo Statistics => _spawnerInfo;

    public event Action<Vector3> ObjectReturned;
    public event Action<SpawnerInfo> StatsChanged;

    private void OnValidate()
    {
        if (_poolCapacity > _poolMaxSize)
            _poolCapacity = _poolMaxSize - 1;

        if (_poolCapacity < MinPoolCapacity)
            _poolCapacity = MinPoolCapacity;
    }

    protected virtual void Awake()
    {
        InitializeStatistics();
        InitializePool();
    }

    protected virtual void Start()
    {
        if (_enableAutoSpawn && _spawnRate > 0)
        {
            InvokeRepeating(nameof(SpawnInternal), _startDelay, _spawnRate);
        }
    }

    private void InitializeStatistics()
    {
        _spawnerInfo = new SpawnerInfo(_prefab.name);
        NotifyStatsChanged();
    }

    private void InitializePool()
    {
        _pool = new ObjectPool<T>(
            createFunc: CreatePooledObject,
            actionOnGet: OnGetFromPool,
            actionOnRelease: OnReleaseToPool,
            actionOnDestroy: OnDestroyPooledObject,
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    private T CreatePooledObject()
    {
        _spawnerInfo.IncreaseCreatedCount();
        NotifyStatsChanged();
        
        return Instantiate(_prefab, transform);
    }
    
    private void SpawnInternal()
    {
        GetObject();
    }

    public void Spawn()
    {
        GetObject();
    }

    public void SpawnAt(Vector3 position)
    {
        T pooledObject = GetObject();
        pooledObject.transform.position = position;
    }

    protected T GetObject()
    {
        T pooledObject = _pool.Get();
        
        _spawnerInfo.IncreaseSpawnedCount();
        _spawnerInfo.UpdateActiveCount(_pool.CountActive);
        NotifyStatsChanged();

        return pooledObject;
    }

    private void OnGetFromPool(T pooledObject)
    {
        pooledObject.gameObject.SetActive(true);
        pooledObject.LifetimeExpired += ReturnToPool;
        
        ConfigureObject(pooledObject);
    }

    private void OnReleaseToPool(T pooledObject)
    {
        Vector3 returnPosition = pooledObject.transform.position;

        pooledObject.LifetimeExpired -= ReturnToPool;
        pooledObject.gameObject.SetActive(false);

        _spawnerInfo.UpdateActiveCount(_pool.CountActive);
        NotifyStatsChanged();

        OnObjectReturned(pooledObject);
        ObjectReturned?.Invoke(returnPosition);
    }

    private void OnDestroyPooledObject(T pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    private void ReturnToPool(PoolableObject poolable)
    {
        if (poolable is T typedObject)
        {
            _pool.Release(typedObject);
        }
    }

    private void ConfigureObject(T pooledObject)
    {
        SetupPosition(pooledObject);
        pooledObject.ResetState();
        pooledObject.StartLifetime();
        
        OnObjectConfigured(pooledObject);
    }
    
    private void NotifyStatsChanged()
    {
        StatsChanged?.Invoke(_spawnerInfo);
    }
    
    protected abstract void SetupPosition(T pooledObject);
    protected virtual void OnObjectConfigured(T pooledObject) { }
    protected virtual void OnObjectReturned(T pooledObject) { }
}
