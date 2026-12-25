using R3;
using System;

public sealed class TitleViewModel : IDisposable
{
    private readonly SceneTransitionService sceneTransition;

    private readonly ReactiveProperty<bool> transitionFailed = new(false);

    public ReadOnlyReactiveProperty<bool> TransitionFailed => transitionFailed;

    public TitleViewModel(SceneTransitionService sceneTransition)
    {
        this.sceneTransition = sceneTransition;
    }

    public void StartGame()
    {
        if (sceneTransition.IsLoading) return;

        transitionFailed.Value = false;

        if (!sceneTransition.TryStartGame())
        {
            transitionFailed.Value = true;
        }
    }

    public void Dispose()
    {
        transitionFailed.Dispose();
    }
}
