using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//カメラの動き方のリスト
public enum MoveType { Linear, Easing, Manual };
public enum ChangeType { Fade, Instant };

[CreateAssetMenu(menuName = "CameraSetting")]
public class CameraSetting : ScriptableObject
{
    [Header("カメラの初期設定")]
    // [SerializeField] private Camera _defaultCamera; //デフォルトのカメラは、CameraInstallerで設定しています。
    // public Camera defaultCamera => _defaultCamera;
    [SerializeField] private Vector2 _defaultCameraPosition = Vector2.zero;
    public Vector2 defaultCameraPosition => _defaultCameraPosition;

    [Header("カメラ移動")]
    [SerializeField] private MoveType _moveType = MoveType.Linear;

    [Header("カメラ切り替え")]
    [SerializeField] private ChangeType _changeType = ChangeType.Instant;

    // 外からは読み取りのみのアクセス
    public MoveType MoveType => _moveType;
    public ChangeType ChangeType => _changeType;
}
