using System.Collections.Generic; //
using System.Linq; //
using Unity.Cinemachine;
using UnityEngine;
public interface ICameraChanger
{
    void ChangeTo(CinemachineCamera nextCamera);
}
public interface ICameraMover
{
    void MoveTo(Vector2 nextPosition);
}

public class CameraManager : ICameraChanger, ICameraMover
{
    private readonly Dictionary<ChangeType, IChangeCamera> _changeDict;
    private readonly Dictionary<MoveType, IMoveCamera> _moveDict;
    private readonly CameraSetting _setting;

    public CameraManager(
        IReadOnlyList<IChangeCamera> changeDict,
        IReadOnlyList<IMoveCamera> moveDict,
        CameraSetting setting
    )
    {
        _changeDict = changeDict.ToDictionary(x => x.Type);
        _moveDict = moveDict.ToDictionary(x => x.Type);
        _setting = setting;
    }

    public void ChangeCamera(CinemachineCamera nextCamera, ChangeType? type = null)
    {
        ChangeType targetType = type ?? _setting.defaultChangeType;
        if (_changeDict.TryGetValue(targetType, out var dict))
        {
            dict.ChangeCamera(nextCamera);
            return;
        }
        Debug.Log($"{targetType}は未登録です");
    }

    public void MoveCamera(Vector2 nextPosition, MoveType? type = null, float? moveTime = null)
    {
        MoveType targetType = type ?? _setting.defaultMoveType;
        float duration = moveTime ?? targetType switch
        {
            MoveType.Linear => _setting.linearMoveTime,
            MoveType.Easing => _setting.easingMoveTime,
            _ => 0f
        };

        if (_moveDict.TryGetValue(targetType, out var dict))
        {
            dict.MoveCamera(nextPosition, duration);
            return;
        }
        Debug.Log($"{targetType}は未登録です");
    }
    public void ChangeTo(CinemachineCamera nextCamera) => ChangeCamera(nextCamera);
    public void MoveTo(Vector2 nextPosition) => MoveCamera(nextPosition);
}
