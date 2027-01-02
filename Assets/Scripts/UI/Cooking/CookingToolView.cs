using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// ドロップを受け取る
/// </summary>
public class CookingToolView : MonoBehaviour, IDropHandler
{
    [SerializeField] private CookingMethod method;

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (!eventData.pointerDrag.TryGetComponent<FoodView>(
                out var foodView))
            return;

        Debug.Log($"{method}で調理します");

        foodView.Cook(method);
    }
}
