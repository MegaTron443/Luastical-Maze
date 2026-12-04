using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

[MoonSharpUserData]
public class LuaEntity : LuaExtension
{
    [SerializeField] private bool isEditAble;
    [SerializeField] private Color outlineColor = Color.yellow;
    [SerializeField] private float outlineThickness = 0.2f;

    private static readonly Dictionary<string, LuaEntity> _entities = new();

    [SerializeField] private string entityName;
    private Rigidbody2D _rb;
    private SpriteRenderer _sr;
    private GameObject _outlineObj;

    public string Name => entityName;

    public bool IsEditAble
    {
        get => isEditAble;
        set
        {
            isEditAble = value;
            UpdateOutline();
        }
    }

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
        _sr = GetComponent<SpriteRenderer>();

        if (string.IsNullOrEmpty(entityName)) entityName = gameObject.name;
        _entities[entityName] = this;
    }

    protected override void Start()
    {
        base.Start();
        UpdateOutline();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!Application.isPlaying) return;
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null) UpdateOutline();
        };
    }
#endif

    public void UpdateOutline()
    {
        if (_sr == null) _sr = GetComponent<SpriteRenderer>();
        if (_sr == null) return;

        if (!isEditAble)
        {
            if (_outlineObj != null) _outlineObj.SetActive(false);
            return;
        }

        if (_outlineObj == null)
        {
            _outlineObj = new GameObject("EditableOutline");
            _outlineObj.transform.SetParent(transform, false);

            var outlineSr = _outlineObj.AddComponent<SpriteRenderer>();
            outlineSr.sprite = _sr.sprite;
            outlineSr.color = outlineColor;
            outlineSr.sortingLayerID = _sr.sortingLayerID;
            outlineSr.sortingOrder = _sr.sortingOrder - 1;
        }

        Vector3 parentScale = transform.lossyScale;
        float scaleX = parentScale.x != 0 ? 1f + (outlineThickness / Mathf.Abs(parentScale.x)) : 1.08f;
        float scaleY = parentScale.y != 0 ? 1f + (outlineThickness / Mathf.Abs(parentScale.y)) : 1.08f;
        _outlineObj.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        _outlineObj.SetActive(true);
    }

    protected override void OnDestroy()
    {
        _entities.Remove(entityName);
        base.OnDestroy();
    }
}
