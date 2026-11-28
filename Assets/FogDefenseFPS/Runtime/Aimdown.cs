using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 정조준(ADS) 컴포넌트 - Unity 6 / Input System 기준.
/// 
/// 권장 계층 구조:
///   Player
///   └ CameraRoot
///      └ Main Camera (playerCamera)
///         └ WeaponRoot (weaponRoot)   ← 이 스크립트가 위치/회전을 제어
///            └ 무기 모델
///               └ SightAnchor (sightAnchor) ← 조준경/가늠자 위치에 빈 오브젝트
/// 
/// 다른 스크립트(이동, 시점 회전, 무기 흔들림)는 아래 프로퍼티를 읽어 감도/속도를 보정하세요.
/// </summary>
[DisallowMultipleComponent]
public class AimDownSights : MonoBehaviour
{
    public enum AimMode { Hold, Toggle }

    [Header("참조")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform weaponRoot;
    [SerializeField] private Transform sightAnchor;

    [Header("입력")]
    [Tooltip("비워두면 마우스 오른쪽 버튼을 기본 입력으로 사용합니다.")]
    [SerializeField] private InputActionReference aimActionReference;
    [SerializeField] private AimMode aimMode = AimMode.Hold;

    [Header("전환 속도")]
    [SerializeField, Min(0.01f)] private float aimInTime = 0.18f;
    [SerializeField, Min(0.01f)] private float aimOutTime = 0.14f;
    [SerializeField] private AnimationCurve blendCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("시야각 (FOV)")]
    [SerializeField, Range(10f, 90f)] private float adsFov = 45f;

    [Header("무기 위치 미세 조정 (카메라 기준 로컬)")]
    [SerializeField] private Vector3 adsPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 adsRotationOffsetEuler = Vector3.zero;

    [Header("정조준 중 보정 배율")]
    [SerializeField, Range(0.05f, 1f)] private float lookSensitivityMultiplier = 0.6f;
    [SerializeField, Range(0.05f, 1f)] private float moveSpeedMultiplier = 0.6f;
    [SerializeField, Range(0f, 1f)] private float swayMultiplier = 0.3f;

    // ───────── 외부 공개 값 ─────────

    /// <summary>정조준 상태가 바뀔 때 호출됩니다. (true = 정조준 시작)</summary>
    public event Action<bool> AimStateChanged;

    /// <summary>목표가 정조준인지 여부 (전환 중에도 true).</summary>
    public bool IsAiming { get; private set; }

    /// <summary>0(견착 전) ~ 1(완전 정조준). 커브 적용 후 값.</summary>
    public float AimBlend { get; private set; }

    /// <summary>시점 회전 스크립트에서 감도에 곱하세요.</summary>
    public float CurrentLookSensitivityMultiplier => Mathf.Lerp(1f, lookSensitivityMultiplier, AimBlend);

    /// <summary>이동 스크립트에서 최대 속도(또는 가속도)에 곱하세요.</summary>
    public float CurrentMoveSpeedMultiplier => Mathf.Lerp(1f, moveSpeedMultiplier, AimBlend);

    /// <summary>무기 흔들림(sway) 세기에 곱하세요.</summary>
    public float CurrentSwayMultiplier => Mathf.Lerp(1f, swayMultiplier, AimBlend);

    // ───────── 내부 상태 ─────────

    private InputAction aimAction;
    private bool ownsAction;

    private bool holdPressed;
    private bool toggledOn;
    private bool blocked;

    private float progress; // 선형 진행도 0~1

    private float hipFov;
    private Vector3 hipLocalPosition;
    private Quaternion hipLocalRotation;
    private Vector3 adsLocalPosition;
    private Quaternion adsLocalRotation;

    private void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        if (playerCamera == null || weaponRoot == null || sightAnchor == null || weaponRoot.parent == null)
        {
            Debug.LogError($"{nameof(AimDownSights)}: playerCamera / weaponRoot(부모 필요) / sightAnchor를 확인하세요.", this);
            enabled = false;
            return;
        }

        if (aimActionReference != null)
        {
            aimAction = aimActionReference.action;
        }
        else
        {
            aimAction = new InputAction("Aim", InputActionType.Button, "<Mouse>/rightButton");
            ownsAction = true;
        }

        hipFov = playerCamera.fieldOfView;
        RecalibratePose();
    }

    private void OnEnable()
    {
        if (aimAction == null) return;

        aimAction.started += OnAimStarted;
        aimAction.canceled += OnAimCanceled;
        aimAction.Enable();
    }

    private void OnDisable()
    {
        if (aimAction == null) return;

        aimAction.started -= OnAimStarted;
        aimAction.canceled -= OnAimCanceled;
        if (ownsAction) aimAction.Disable();

        holdPressed = false;
        toggledOn = false;
    }

    private void OnDestroy()
    {
        if (ownsAction) aimAction?.Dispose();
    }

    private void OnAimStarted(InputAction.CallbackContext _)
    {
        if (aimMode == AimMode.Hold) holdPressed = true;
        else toggledOn = !toggledOn;
    }

    private void OnAimCanceled(InputAction.CallbackContext _)
    {
        if (aimMode == AimMode.Hold) holdPressed = false;
    }

    private void Update()
    {
        bool wantsAim = aimMode == AimMode.Hold ? holdPressed : toggledOn;
        bool target = wantsAim && !blocked;

        if (target != IsAiming)
        {
            IsAiming = target;
            AimStateChanged?.Invoke(IsAiming);
        }

        float duration = IsAiming ? aimInTime : aimOutTime;
        progress = Mathf.MoveTowards(progress, IsAiming ? 1f : 0f, Time.deltaTime / duration);
        AimBlend = blendCurve.Evaluate(progress);
    }

    // 애니메이션/흔들림 이후에 적용되도록 LateUpdate에서 처리
    private void LateUpdate()
    {
        playerCamera.fieldOfView = Mathf.Lerp(hipFov, adsFov, AimBlend);

        weaponRoot.SetLocalPositionAndRotation(
            Vector3.Lerp(hipLocalPosition, adsLocalPosition, AimBlend),
            Quaternion.Slerp(hipLocalRotation, adsLocalRotation, AimBlend));
    }

    // ───────── 공개 메서드 ─────────

    /// <summary>
    /// 달리기, 재장전, 점프 등으로 정조준을 막거나 해제할 때 사용합니다.
    /// 막는 순간 토글 상태도 초기화됩니다.
    /// </summary>
    public void SetBlocked(bool value)
    {
        blocked = value;
        if (value) toggledOn = false;
    }

    /// <summary>무기를 교체했거나 SightAnchor 위치를 바꾼 뒤 호출해 정조준 포즈를 다시 계산합니다.</summary>
    public void RecalibratePose()
    {
        // 견착 전(hip) 포즈를 기준으로 계산해야 하므로 현재 값을 임시 보관
        Vector3 currentPos = weaponRoot.localPosition;
        Quaternion currentRot = weaponRoot.localRotation;

        if (progress > 0f)
        {
            weaponRoot.SetLocalPositionAndRotation(hipLocalPosition, hipLocalRotation);
        }
        else
        {
            hipLocalPosition = currentPos;
            hipLocalRotation = currentRot;
        }

        // SightAnchor가 카메라 정중앙(x=0, y=0)에 오도록 이동량 계산 (깊이 z는 유지)
        Vector3 anchorInCamera = playerCamera.transform.InverseTransformPoint(sightAnchor.position);
        Vector3 shiftInCamera = new Vector3(-anchorInCamera.x, -anchorInCamera.y, 0f) + adsPositionOffset;

        Vector3 shiftInWorld = playerCamera.transform.TransformVector(shiftInCamera);
        Vector3 shiftInParent = weaponRoot.parent.InverseTransformVector(shiftInWorld);

        adsLocalPosition = hipLocalPosition + shiftInParent;
        adsLocalRotation = hipLocalRotation * Quaternion.Euler(adsRotationOffsetEuler);

        weaponRoot.SetLocalPositionAndRotation(currentPos, currentRot);
    }

    /// <summary>FOV를 런타임에 바꿀 때(옵션 메뉴 등) 호출하세요.</summary>
    public void SetHipFov(float fov) => hipFov = fov;
}