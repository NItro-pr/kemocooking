using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

/// <summary>
/// ドロップを受け取る
/// </summary>
public class CookingToolView : MonoBehaviour, IDropHandler
{
    [SerializeField] private CookingMethod method;

    private CookingViewModel viewModel;

    [Inject]
    public void Construct(CookingViewModel viewModel)
    {
        this.viewModel = viewModel;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        if (!eventData.pointerDrag.TryGetComponent<FoodView>(
                out var foodView))
            return;

        Debug.Log($"{method}で調理します");

        viewModel.Cook(method);
    }
}
