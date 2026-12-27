using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;


 public enum MoveType
{
     Linear,
     Easing,
     Manual
};
public enum ChangeType
{
     Fade,
     Instant
};

[CreateAssetMenu(menuName = "CameraSetting")]
public class CameraSetting : ScriptableObject
{

    [Header("カメラ移動のデフォルト")]
    [SerializeField] private MoveType _defaultMoveType = MoveType.Easing;

    [Header("カメラ変更のデフォルト")]
    [SerializeField] private ChangeType _defaultChangeType = ChangeType.Fade;

    [Header("カメラ自体のデフォルト(カメラ自体のデフォルト)")]
    [SerializeField] private Vector2 _defaultCameraPosition = Vector2.zero;
    [SerializeField] private float _defaultCameraZ = -10f;
    [SerializeField] private int _activePriority = 10;
    [SerializeField] private int _inactivePriority = 0;
    //[SerializeField] private CinemachineCamera _camera; //

    [Header("詳細設定")]
    // カメラ移動
    // Linear
    [Header("Linear")]
    [Min(0f)] // 入力は非負のみ受け付ける
    [SerializeField] float _linearMoveTime = 0.5f;
    // Easing
    [Header("Easing")]
    [Min(0f)]
    [SerializeField] float _easingMoveTime = 0.5f;
    [SerializeField] private AnimationCurve _easingCurve = AnimationCurve.EaseInOut(0f, 0f, 1f ,1f) ;// AnimationCurve:Inspectorでグラフを見れる.

    // カメラ変更
    // Fade
    [Header("Fade")]
    [Min(0f)]
    [SerializeField] private float _fadeBlendTime = 0.5f;
    [SerializeField] private CinemachineBlendDefinition.Styles _fadeBlendStyle = CinemachineBlendDefinition.Styles.EaseInOut;
    // Instant
    //[Header("Instant")]
    //[Min(0f)]






    // 以下、変数の引き渡し用
    public MoveType defaultMoveType => _defaultMoveType;
    public ChangeType defaultChangeType => _defaultChangeType;
    public Vector2 defaultCameraPosition => _defaultCameraPosition;
    public float defaultCameraZ => _defaultCameraZ;
    public int activePriority => _activePriority;
    public int inactivePriority => _inactivePriority;

    public float linearMoveTime => _linearMoveTime;
    public float easingMoveTime => _easingMoveTime;
    public AnimationCurve easingCurve => _easingCurve;

    public float fadeBlendTime => _fadeBlendTime;
    public CinemachineBlendDefinition.Styles fadeBlendStyle => _fadeBlendStyle;


    //public CinemachineCamera camera => _camera; //
}
