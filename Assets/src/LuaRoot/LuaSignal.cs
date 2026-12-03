using System;
using System.Collections.Generic;
using MoonSharp.Interpreter;
public sealed class LuaSignal
{
    private readonly List<Closure> _listeners = new();

    public LuaConnection Connect(Closure callback)
    {
        if (callback == null) throw new ScriptRuntimeException("Callback cannot be nil.");
        _listeners.Add(callback);
        var conn = new LuaConnection(() => _listeners.Remove(callback));
        LuaRoot.Instance?.TrackConnection(conn);
        return conn;
    }

    public void Fire(params object[] args)
    {
        for (int i = _listeners.Count - 1; i >= 0; i--)
        {
            _listeners[i].Call(args);
        }
    }

    public void Clear() => _listeners.Clear();
}