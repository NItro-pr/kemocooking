using UnityEngine.InputSystem;
using VContainer.Unity;

public class MenuUITestEntryPoint: ITickable
{
    private readonly MenuViewModel viewModel;
    private readonly InputAction cancelAction;

    public MenuUITestEntryPoint(MenuViewModel viewModel)
    {
        this.viewModel = viewModel;
        cancelAction = InputSystem.actions.FindAction(
            "UI/Cancel",
            throwIfNotFound: true);
    }

    public void Tick()
    {
        if (cancelAction.WasPressedThisFrame())
        {
            viewModel.Back();
        }
    }
}
