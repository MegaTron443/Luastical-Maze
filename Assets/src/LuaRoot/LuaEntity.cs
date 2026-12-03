using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

[MoonSharpUserData]
public class LuaEntity : LuaExtension
{
    private static readonly Dictionary<string, LuaEntity> _entities = new();

    [SerializeField] private string entityName;
    private Rigidbody2D _rb;

    public string Name => entityName;

    public float X
    {
        get => transform.position.x;
        set => transform.position = new Vector3(value, transform.position.y, transform.position.z);
    }

    public float Y
    {
        get => transform.position.y;
        set => transform.position = new Vector3(transform.position.x, value, transform.position.z);
    }

    public bool Active
    {
        get => gameObject.activeSelf;
        set => gameObject.SetActive(value);
    }

    public void SetVelocity(float vx, float vy)
    {
        if (_rb != null) _rb.linearVelocity = new Vector2(vx, vy);
    }

    public static LuaEntity Get(string name)
    {
        _entities.TryGetValue(name, out var entity);
        return entity;
    }

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (string.IsNullOrEmpty(entityName)) entityName = gameObject.name;
        _entities[entityName] = this;
    }

    protected override void OnDestroy()
    {
        _entities.Remove(entityName);
        base.OnDestroy();
    }
}
