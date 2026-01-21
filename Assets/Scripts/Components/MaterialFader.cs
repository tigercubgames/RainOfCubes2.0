using System.Collections;
using UnityEngine;

public class MaterialFader : MonoBehaviour
{
    private const float FullyOpaque = 1f;
    private const float FullyTransparent = 0f;
    
    private Material _materialInstance;
    private Coroutine _fadeCoroutine;
    private Color _originalColor;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();
        _materialInstance = renderer.material;
        _originalColor = _materialInstance.color;
    }

    public void FadeOut(float duration)
    {
        StopFade();
        _fadeCoroutine = StartCoroutine(FadeToTransparent(duration));
    }

    public void StopFade()
    {
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = null;
        }
    }

    public void ResetOpacity()
    {
        Color color = _originalColor;
        color.a = FullyOpaque;
        _materialInstance.color = color;
    }

    private IEnumerator FadeToTransparent(float duration)
    {
        float fadeSpeed = FullyOpaque / duration;

        while (_materialInstance.color.a > FullyTransparent)
        {
            Color color = _materialInstance.color;
            float newAlpha = Mathf.MoveTowards(color.a, FullyTransparent, fadeSpeed * Time.deltaTime);
            color.a = newAlpha;
            _materialInstance.color = color;
            
            yield return null;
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
