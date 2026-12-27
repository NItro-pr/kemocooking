using UnityEngine;
using Unity.Cinemachine;
using System.Collections;


// カメラ移動
public interface IMoveCamera
{
    MoveType Type { get; } // 読み取り専用
    void MoveCamera(Vector2 nextPosition, float moveTime);
}

// 直線移動
public class CameraLinearMove : IMoveCamera
{
    private readonly CameraCinemachine _cinemachine;
    private readonly CameraSetting _setting;
    public MoveType Type => MoveType.Linear;
    public CameraLinearMove(CameraCinemachine cinemachine, CameraSetting setting)
    {
        _cinemachine = cinemachine;
        _setting = setting;
    }
    public void MoveCamera(Vector2 nextPosition, float moveTime)
    {
        if (moveTime <= 0)
        {
            _cinemachine.StopMoveCoroutine();
            _cinemachine.SetPosition(nextPosition);
            Debug.Log($"Linearでカメラが{nextPosition}に移動しました");
            return;
        }
        _cinemachine.StartMoveCoroutine(MoveRoutine(nextPosition, moveTime));
    }

    private IEnumerator MoveRoutine(Vector2 nextPosition, float moveTime)
    {
        Vector2 startPosition = _cinemachine.currentPosition2D;
        float elapsed = 0f;

        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveTime);　//Clamp01:0~1に収める.elapsed が moveTime を少しオーバーするのの対策.

            Vector2 pos = Vector2.Lerp(startPosition, nextPosition, t); //Lerp:tに応じてまっすぐつなぐ
            _cinemachine.SetPosition(pos);

            yield return null;
        }

        _cinemachine.SetPosition(nextPosition);
        Debug.Log($"Linearでカメラが{nextPosition}に移動しました");
    }

    // イージング
    public class CameraEasingMove : IMoveCamera
    {
        private readonly CameraCinemachine _cinemachine;
        private readonly CameraSetting _setting;
        public MoveType Type => MoveType.Easing;
        public CameraEasingMove(CameraCinemachine cinemachine, CameraSetting setting)
        {
            _cinemachine = cinemachine;
            _setting = setting;
        }
        public void MoveCamera(Vector2 nextPosition, float moveTime)
        {
            if (moveTime <= 0)
            {
                _cinemachine.StopMoveCoroutine();
                _cinemachine.SetPosition(nextPosition);
                Debug.Log($"Linearでカメラが{nextPosition}に移動しました");
            }
            _cinemachine.StartMoveCoroutine(MoveRoutine(nextPosition, moveTime));
        }
        private IEnumerator MoveRoutine(Vector2 nextPosition, float moveTime)
        {
            Vector2 startPosition = _cinemachine.currentPosition2D;
            float elapsed = 0f;

            while (elapsed < moveTime)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / moveTime);
                float easedT = _setting.easingCurve.Evaluate(t);//グラフ（AnimationCurve）の横軸 t を渡すと、その位置の縦軸の値を返す

                Vector2 pos = Vector2.LerpUnclamped(startPosition, nextPosition, easedT);//t を 0〜1 に丸めずにそのまま補間計算する
                _cinemachine.SetPosition(pos);

                yield return null;
            }

            _cinemachine.SetPosition(nextPosition);
            Debug.Log($"Easingでカメラが{nextPosition}に移動しました");
        }
    }
}


// 以下メモ
// イージング：
// 動きのみ：
