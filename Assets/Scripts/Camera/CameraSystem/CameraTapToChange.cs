using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

public class CameraTapToChange : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private CinemachineCamera _targetCamera;

    private ICameraChanger _cameraChanger;

    [Inject]
    public void Construct(ICameraChanger cameraChanger)
    {
        _cameraChanger = cameraChanger;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_cameraChanger == null)
        {
            Debug.LogWarning($"{name}: ICameraChanger が Inject されていません。");
            return;
        }
        _cameraChanger.ChangeTo(_targetCamera);
    }
}
