using MoonSharp.Interpreter;
using UnityEngine;

[MoonSharpUserData]
public class LuaButton : LuaEntity
{
    [Header("Button Settings")]
    [SerializeField] private bool useTrigger = true;
    [SerializeField] private Color pressedColor = Color.green;

    private SpriteRenderer _buttonSr;
    private Color _defaultColor;
    private int _objectsOnButton = 0;

    public bool IsPressed => _objectsOnButton > 0;

    protected override void Start()
    {
        base.Start();
        _buttonSr = GetComponent<SpriteRenderer>();
        if (_buttonSr != null) _defaultColor = _buttonSr.color;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!useTrigger || other.isTrigger) return;
        HandlePress(other.gameObject);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!useTrigger || other.isTrigger) return;
        HandleRelease(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (useTrigger) return;
        HandlePress(collision.gameObject);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (useTrigger) return;
        HandleRelease(collision.gameObject);
    }

    private void HandlePress(GameObject presser)
    {
        _objectsOnButton++;
        if (_objectsOnButton == 1)
        {
            if (_buttonSr != null) _buttonSr.color = pressedColor;

            Call();
        }
    }

    private void HandleRelease(GameObject presser)
    {
        _objectsOnButton = Mathf.Max(0, _objectsOnButton - 1);
        if (_objectsOnButton == 0)
        {
            if (_buttonSr != null) _buttonSr.color = _defaultColor;
        }
    }
}
