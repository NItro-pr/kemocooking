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
    [SerializeField] private Vector2 _startPosition = Vector2.zero;
    [SerializeField] private Vector2 _fridgePosition = Vector2.zero;
    [SerializeField] private Vector2 _kitchenPosition = Vector2.zero;
    public Vector2 startPosition => _startPosition;
    public Vector2 fridgePosition => _fridgePosition;
    public Vector2 kitchenPosition => _kitchenPosition;
    [Header("カメラ移動の詳細")]
    //Linear

    //Easing

    //Manual

    [Header("カメラ切り替え")]
    [SerializeField] private ChangeType _changeType = ChangeType.Instant;
    [Header("カメラ切り替えの詳細")]
    //Fade
    [SerializeField] private float fadeInTime = 0f;
    [SerializeField] private float fadeHoldTime = 0f;
    [SerializeField] private float fadeOutTime = 0f;
    [SerializeField] private Color fadeHoldColor = new Color(1f, 1f, 1f, 0f);
    //Instant

    // 外からは読み取りのみのアクセス
    public MoveType MoveType => _moveType;
    public ChangeType ChangeType => _changeType;
}
