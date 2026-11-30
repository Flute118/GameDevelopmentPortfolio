using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    private float distance;
    [SerializeField] private float distanceScale = 1.5f;
    [SerializeField] private float mouseSensitivity = 200f;
    private float maxPitch = 80f; //最大pitch(上)
    private float minPitch = -80f; //最低pitch(下)
    private float pitch; //上下
    private float yaw; //左右

    public void SetTarget(Transform newTarget, float size) //カメラのターゲットを決定
    {
        target = newTarget;
        distance = size * distanceScale; //カメラ距離はstage.sizeのdistanceScale倍
        UpdateCameraTransform();
        
        Vector3 dir = (transform.position - target.position).normalized;
        AngleReset();
    }

    public void AngleReset() //カメラの向きを初期化
    {
        pitch = 0f;
        yaw = 0f;
    }

    void Update()
    {
        if (GameStateManager.Instance.CurrentState != GameState.Playing)
            return;
        HandleMouseInput();
        UpdateCameraTransform();
    }

    private void HandleMouseInput() //マウスの動きを検出
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 delta = mouse.delta.ReadValue();

        yaw += delta.x * mouseSensitivity * Time.deltaTime;
        pitch -= delta.y * mouseSensitivity * Time.deltaTime;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch); //上下は制限あり(視界反転防止)
    }

    private void UpdateCameraTransform() //カメラの向きを更新
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 offset = rotation * Vector3.back * distance;

        transform.position = target.position + offset;
        transform.LookAt(target.position);
    }    
}
