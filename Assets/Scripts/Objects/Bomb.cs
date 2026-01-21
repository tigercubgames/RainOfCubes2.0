using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MaterialFader))]
[RequireComponent(typeof(Exploder))]
public class Bomb : PoolableObject
{
    private MaterialFader _fader;
    private Exploder _exploder;

    protected override void Awake()
    {
        base.Awake();
        _fader = GetComponent<MaterialFader>();
        _exploder = GetComponent<Exploder>();
    }

    protected override bool ShouldStartLifetimeImmediately() => true;

    protected override void OnLifetimeStarted()
    {
        _fader.FadeOut(LifetimeSeconds);
    }

    protected override void OnLifetimeEnded()
    {
        _exploder?.Explode(transform.position);
    }

    protected override void ResetCustomState()
    {
        _fader.StopFade();
        _fader.ResetOpacity();
    }
}
