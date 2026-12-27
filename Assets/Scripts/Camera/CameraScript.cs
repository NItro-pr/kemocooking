using UnityEngine;
using Unity.Cinemachine;


// MainCameraに貼り付ける用のScript 
public class CameraScript : MonoBehaviour
{
    [SerializeField] private CinemachineBrain _brain;
    [SerializeField] private CinemachineCamera _initialCamera;

    // 読み取り用
    public CinemachineBrain brain => _brain;
    public CinemachineCamera initialCamera => _initialCamera;
}
