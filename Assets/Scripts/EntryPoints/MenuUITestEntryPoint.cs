using R3;
using System;
using UnityEngine.InputSystem;
using VContainer.Unity;

public class MenuUITestEntryPoint : ITickable, IDisposable
{
    private readonly MenuViewModel viewModel;
    private readonly InputAction cancelAction;
    private readonly IDisposable pauseSubscription;

    public MenuUITestEntryPoint(
        MenuViewModel viewModel,
        PauseService pauseService
        )
    {
        this.viewModel = viewModel;
        cancelAction = InputSystem.actions.FindAction(
            "UI/Cancel",
            throwIfNotFound: true);

        /* メニューの開閉状態を監視
         * 例えば Closed → Main → Save → Main → Settings → Main → Closed の順番で画面を遷移したとすると、
         * Select を通した後は false → true → true → true → true → true → false、
         * DistinctUntilChanged を通した後は false → true → false になり、メニューの開閉状態が変化したときに、実際の停止・再開処理を呼び出すことができる
         */
        pauseSubscription = viewModel.CurrentPage
            .Select(page => page != MenuPage.Closed)
            .DistinctUntilChanged()
            .Subscribe(isOpen =>
            {
                if (isOpen)
                    pauseService.Pause();
                else
                    pauseService.Resume();
            });
    }

    public void Tick()
    {
        if (cancelAction.WasPressedThisFrame())
        {
            viewModel.Back();
        }
    }

    public void Dispose()
    {
        //購読解除
        pauseSubscription.Dispose();
    }
}
