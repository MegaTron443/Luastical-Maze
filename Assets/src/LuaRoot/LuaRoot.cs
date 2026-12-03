using System;
using System.Collections.Generic;
using System.IO;
using MoonSharp.Interpreter;
using UnityEngine;

public class LuaRoot : MonoBehaviour
{
    public static LuaRoot Instance { get; private set; }
    private readonly List<LuaConnection> _activeConnections = new();
    private Script _script;

    void Awake()
    {
        Instance = this;
        UserData.RegisterAssembly(typeof(LuaRoot).Assembly);
        UserData.RegisterType<LuaHook>();

        _script = new Script(CoreModules.Preset_SoftSandbox);
        _script.Globals["World"] = typeof(LuaEntity);
        _script.Globals["LuaHook"] = typeof(LuaHook);
        _script.Globals["log"] = (Action<DynValue>)(x => Debug.Log(x.ToPrintString()));
    }

    void Start()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "scripts/Test.lua");
        if (!File.Exists(path))
        {
            Debug.LogError($"Lua file not found at: {path}");
            return;
        }

        _script.DoString(File.ReadAllText(path), null, path);
        Debug.Log("LuaRoot initialized");
    }

    public void TrackConnection(LuaConnection connection) => _activeConnections.Add(connection);

    public void ResetRoomConnections()
    {
        for (int i = _activeConnections.Count - 1; i >= 0; i--)
            _activeConnections[i].Disconnect();
        _activeConnections.Clear();
    }

    void OnDestroy()
    {
        ResetRoomConnections();
        if (Instance == this) Instance = null;
    }
}
