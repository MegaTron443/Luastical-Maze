using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;
using System;

[MoonSharpUserData]
public abstract class LuaExtension : MonoBehaviour
{
    private readonly Dictionary<LuaHook, LuaSignal> _signals = new();

    public LuaConnection On(LuaHook hook, Closure callback)
    {
        if (!_signals.TryGetValue(hook, out var signal))
        {
            signal = new LuaSignal();
            _signals[hook] = signal;
        }
        return signal.Connect(callback);
    }

    protected void FireHook(LuaHook hook, params object[] args)
    {
        if (_signals.TryGetValue(hook, out var signal))
            signal.Fire(args);
    }

    protected virtual void Start() => FireHook(LuaHook.Start);
    protected virtual void Update() => FireHook(LuaHook.Update, Time.deltaTime);
    protected virtual void FixedUpdate() => FireHook(LuaHook.FixedUpdate, Time.fixedDeltaTime);
    public virtual void Call() => FireHook(LuaHook.Call);

    protected virtual void OnDestroy()
    {
        FireHook(LuaHook.OnDestroy);
        foreach (var signal in _signals.Values)
            signal.Clear();
        _signals.Clear();
    }
}
