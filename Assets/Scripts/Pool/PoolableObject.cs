using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class PoolableObject : MonoBehaviour
{
    private const int MinLifetimeSeconds = 3;
    private const int MaxLifetimeSeconds = 5;
    private const int AgingIntervalSeconds = 1;

    private Rigidbody _rigidbody;
    private Coroutine _agingCoroutine;
    private WaitForSeconds _agingWait;
    private int _lifetimeSeconds;
    private int _currentAge;

    public event Action<PoolableObject> LifetimeExpired;
    protected int LifetimeSeconds => _lifetimeSeconds;
    protected bool IsDead => _currentAge >= _lifetimeSeconds;

    protected virtual void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _agingWait = new WaitForSeconds(AgingIntervalSeconds);
    }

    public void ResetState()
    {
        _currentAge = 0;
        _lifetimeSeconds = UnityEngine.Random.Range(MinLifetimeSeconds, MaxLifetimeSeconds);
        ResetPhysics();
        ResetCustomState();
    }

    public void StartLifetime()
    {
        if (ShouldStartLifetimeImmediately())
        {
            StartCountdown();
            OnLifetimeStarted(); 
        }
    }

    protected void StartCountdown()
    {
        StopCountdown();
        _agingCoroutine = StartCoroutine(LifetimeCountdown());
    }

    protected void StopCountdown()
    {
        if (_agingCoroutine != null)
        {
            StopCoroutine(_agingCoroutine);
            _agingCoroutine = null;
        }
    }

    private IEnumerator LifetimeCountdown()
    {
        WaitForSeconds wait = new WaitForSeconds(AgingIntervalSeconds);
    
        while (IsDead == false)
        {
            _currentAge++;
            yield return wait;
        }

        OnLifetimeEnded();
        LifetimeExpired?.Invoke(this);
    }

    private void ResetPhysics()
    {
        transform.rotation = Quaternion.identity;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    protected virtual bool ShouldStartLifetimeImmediately() => false;
    protected virtual void ResetCustomState() { }
    protected virtual void OnLifetimeStarted() { }
    protected virtual void OnLifetimeEnded() { }
}
