using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseManagerUltraOptimized : PersistentSingleton<MouseManagerUltraOptimized>
{
    [SerializeField] private Texture2D MouseDown;
    [SerializeField] private Texture2D MouseDefault;
    
    private const float HOTSPOT_X = 18f; // (1 * 16) + 4
    private const float HOTSPOT_Y = 18f; // (1 * 16) + 4

    private readonly Vector2 _hotspot = new Vector2(HOTSPOT_X, HOTSPOT_Y);
    private Texture2D _currentCursor;
    private bool isMouseDown = false;

    private void Start()
    {
        SetCursorOptimized(MouseDefault);
    }

    private void Update()
    {

        bool anyMouseDown = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);
        bool anyMouseUp = Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1);

        if (anyMouseDown && !isMouseDown)
        {
            isMouseDown = true;
            SetCursorOptimized(MouseDown);
        }

        if (anyMouseUp && isMouseDown)
        {
            isMouseDown = false;
            SetCursorOptimized(MouseDefault);
        }
    }

    private void SetCursorOptimized(Texture2D texture)
    {
        if (_currentCursor != texture)
        {
            _currentCursor = texture;
            Cursor.SetCursor(texture, _hotspot, CursorMode.Auto);
        }
    }
}