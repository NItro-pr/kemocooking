using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;


public class CameraTapToMove : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Transform _targetPoint;
    [SerializeField] private Vector2 _targetPosition;
    private ICameraMover _cameraMover;

    [Inject]
    public void Construct(ICameraMover cameraMover)
    {
        _cameraMover = cameraMover;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_cameraMover == null)
        {
            Debug.LogWarning($"{name}: ICameraMover が Inject されていません");
            return;
        }

        Vector2 destination;
        if(_targetPoint != null)
        {
            destination = (Vector2)_targetPoint.position;
        }
        else
        {
            destination = _targetPosition;
        }

        _cameraMover.MoveTo(destination);
    }
}




// 以下は個人的なメモです
// [Inject} --- VContainer resolver.Inject(target) が呼ばれたとき、
//              VContainer がこの印を見つけてメソッドを実行
// メソッド注入 --- new 時にコンストラクタ的なものを、Monobehaviourでは使えないため、Constructメソッドを作って、ここに依存オブジェクトを流す,
// オブジェクトがクリックされたときに PointerEventData オブジェクトが呼び出される.
// IPointerClickHandler
// 条件 ? true : false
// 型? でnullを持てる(null許容値型)
// A ?. B --- A != null => B を実行(null条件演算子)
// A ?? B --- A != null => A else B(null合体演算子)
