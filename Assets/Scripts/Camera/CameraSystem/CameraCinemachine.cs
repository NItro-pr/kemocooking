using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

// カメラでCinemachineを用いるためのScriptです
// 内部で既にCinemachineを用いています
public class CameraCinemachine
{
    private readonly CinemachineBrain _brain;
    private readonly CameraSetting _setting;
    private Coroutine _moveCoroutine;
    public CinemachineCamera currentCamera { get; private set; }　// 読み取り専用,代入はこの中でだけ.
    public Vector2 currentPosition2D => currentCamera != null
        ? (Vector2)currentCamera.transform.position
        : _setting.defaultCameraPosition;
   


    public CameraCinemachine(CameraScript cameraScript, CameraSetting setting) 
    {
        _brain = cameraScript.brain;
        _setting = setting;
        currentCamera = cameraScript.initialCamera;
    }

    // カメラの切り替え処理
    public void SwitchPriority(CinemachineCamera nextCamera)
    {
        if (nextCamera == null )
        {
            Debug.Log($"切り替え先のカメラ{nextCamera}がnullです.");
            return;
        }
        if (nextCamera == currentCamera )
        {
            Debug.Log($"切り替え先のカメラ{nextCamera}は現在のカメラと同じです.");
            CancelActiveBlend();
            return;
        }
        if (!nextCamera.isActiveAndEnabled)
        {
            Debug.Log($"切り替え先のカメラ{nextCamera}が無効です.");
            return;
        }
        StopMoveCoroutine(); // 切り替え後にカメラが動くのを避ける
        if (currentCamera != null)
        {
            currentCamera.Priority = _setting.inactivePriority;
        }
        nextCamera.Priority = _setting.activePriority;
        currentCamera = nextCamera;
    }

    // カメラのブレンド
    public void SetDefaultBlend(CinemachineBlendDefinition.Styles style, float time)
    {
        if (_brain == null) return;
        _brain.DefaultBlend = new CinemachineBlendDefinition(style, time);
    }

    // カメラのブレンドをしない
    public void CancelActiveBlend()
    {
        if (_brain == null || _brain.ActiveBlend == null) return;
        _brain.ActiveBlend = null;
    }

    // カメラの位置調整
    public void SetPosition(Vector2 position)
    {
        if (currentCamera == null) return;
        float currentPositionZ = currentCamera.transform.position.z;
        currentCamera.transform.position = new Vector3(position.x, position.y, currentPositionZ);
    }

    // カメラ移動時のフラグ用
    public void StartMoveCoroutine(IEnumerator routine)
    {
        StopMoveCoroutine();
        if (_brain == null || routine == null) return;
        _moveCoroutine = _brain.StartCoroutine(routine);

    }
    public void StopMoveCoroutine()
    {
        if (_moveCoroutine != null && _brain != null)
        {
            _brain.StopCoroutine(_moveCoroutine);
            _moveCoroutine = null;
        }
    }
}





// 以下は実装用の個人用メモです
// protectedは、abstruct等の継承が多く絡む時に使うべき
// mainCameraにはCinemachineBrainを付けて管理
// CinemachineCameraで、移動先や自分自身のカメラ  (MainCamera,virtualCamera)を扱う
// 今どのカメラかは、Priorityで決められる
// DefaultBlend:CinemachineBlendDefinition.Stylesは、Styles.EaseInOut等がある.
// get:値を読む // set: 値を書き込む　 --- { get; set; }:どこからでも変更していい値,
// IEnumerator:「データを1つずつ順番に取り出す」ためのインターフェース.
// Unity のコルーチンでは 「途中で一時停止して、あとから続きを再開できる関数の戻り値」
// yield return null;: 次のフレームまで1回待つ。
// yield return new WaitForSeconds(1f);: 1秒待つ
// 型Coroutine:StartCoroutine() で 実際に再生が始まった1回分の実行インスタンス を指す
// CinemachineBrainには、Start/StopCoroutine()がある.--- というのは嘘(MonoBehabiour)
