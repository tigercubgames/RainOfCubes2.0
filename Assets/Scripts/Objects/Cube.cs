using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Cube : PoolableObject
{
    private static readonly Color DefaultColor = Color.white;

    private Material _materialInstance;
    private bool _hasCollided;

    protected override void Awake()
    {
        base.Awake();
        InitializeRenderer();
    }
    
    private void InitializeRenderer()
    {
        Renderer renderer = GetComponent<Renderer>();
        
        if (renderer == null)
            throw new MissingComponentException($"Renderer component is required on {gameObject.name}");
        
        _materialInstance = renderer.material;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_hasCollided)
            return;

        if (collision.gameObject.TryGetComponent<Platform>(out _))
        {
            HandlePlatformCollision();
        }
    }
    
    private void HandlePlatformCollision()
    {
        _hasCollided = true;
        ChangeColorToRandom();
        StartCountdown();
    }

    protected override void ResetCustomState()
    {
        _hasCollided = false;
        ResetColor();
    }

    private void ChangeColorToRandom()
    {
        if (_materialInstance != null)
        {
            _materialInstance.color = Random.ColorHSV();
        }
    }
    
    private void ResetColor()
    {
        if (_materialInstance != null)
        {
            _materialInstance.color = DefaultColor;
        }
    }

    private void OnDestroy()
    {
        if (_materialInstance != null)
        {
            Destroy(_materialInstance);
        }
    }
}
