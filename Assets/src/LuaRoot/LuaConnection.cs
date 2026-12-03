using System;
using MoonSharp.Interpreter;
[MoonSharpUserData]
public sealed class LuaConnection
{
    private Action _disconnect;
    public bool Connected { get; private set; } = true;

    public LuaConnection(Action disconnect) => _disconnect = disconnect;

    public void Disconnect()
    {
        if (!Connected) return;
        Connected = false;
        _disconnect?.Invoke();
        _disconnect = null;
    }
}