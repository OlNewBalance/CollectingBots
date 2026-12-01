using System;
using UnityEngine;

[Serializable]
public class CooldownService
{
    [SerializeField, Min(0.1f)] private float _cooldownInSeconds;

    private float _cooldownEnd;

    public bool IsCooldownEnded => Time.time >= _cooldownEnd;

    public void Launch() =>
        _cooldownEnd = Time.time + _cooldownInSeconds;
}