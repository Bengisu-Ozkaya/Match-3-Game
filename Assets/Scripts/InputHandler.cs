using System;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private Camera _mainCamera;
    public event Action<int, int, int, int> OnSwipe;

    [SerializeField] private float minSwipeDistance = 0.3f;

    private int _rows;
    private int _cols;
    private bool _isDragging;
    private Vector2 _startWorldPos;
    private int _startRow;
    private int _startCol;

    public void Initialize(int rows, int cols)
    {
        _rows = rows;
        _cols = cols;
        
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _startWorldPos = GetWorldPosition();
            _startCol = Mathf.RoundToInt(_startWorldPos.x);
            _startRow = _rows - 1 - Mathf.RoundToInt(_startWorldPos.y);

            if (_startRow >= 0 && _startRow < _rows && _startCol >= 0 && _startCol < _cols)
            {
                _isDragging = true;
            }
        }

        if (Input.GetMouseButtonUp(0) && _isDragging)
        {
            _isDragging = false;
            Vector2 endWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 delta = endWorldPos - _startWorldPos;

            if (delta.magnitude < minSwipeDistance)
                return;

            int targetRow = _startRow;
            int targetCol = _startCol;
            
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                if (delta.x > 0)
                {
                    targetCol++; //sağa kaydırma
                }
                else
                {
                    targetCol--; //sola kaydırma
                }
            }
            else
            {
                if (delta.y > 0)
                {
                    targetRow--; //yukarı kaydırma
                }
                else
                {
                    targetRow++; // aşağı kaydırma
                }
            }

            if (targetRow >= 0 && targetRow < _rows && targetCol >= 0 && targetCol < _cols)
            {
                OnSwipe?.Invoke(_startRow, _startCol, targetRow, targetCol);
            }
        }
    }
    
    private Vector2 GetWorldPosition()
    {
        Vector3 screenPos = Input.mousePosition;
        screenPos.z = -_mainCamera.transform.position.z;
        return _mainCamera.ScreenToWorldPoint(screenPos);
    }
}