using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;


public class CameraTapToMove : MonoBehaviour
{
    [SerializeField] private Transform _targetPoint;
    [SerializeField] private Vector2 _targetPosition;
    private ICameraMover _cameraMover;

    [Inject]
    public void Construct(ICameraMover cameraMover)
    {
        _cameraMover = cameraMover;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_cameraMover == null)
        {
            Debug.LogWarning($"{name}: ICameraMover が Inject されていません");
            return;
        }

        Vector2 destination = _targetPoint != null
            ? (Vector2)_targetPoint.position
            : _targetPosition;

        _cameraMover.MoveTo(destination);
    }
}
