using UnityEngine;

[DisallowMultipleComponent]
public class WeaponSway : MonoBehaviour
{
    [Header("Покачивание при беге")]
    [SerializeField] private float bobFrequency = 9f;
    [SerializeField] private float bobVerticalAmount = 0.035f;
    [SerializeField] private float bobHorizontalAmount = 0.018f;
    [SerializeField] private float bobSmoothing = 12f;

    [Header("Отдача при выстреле")]
    [SerializeField] private float recoilKickBack = 0.12f;
    [SerializeField] private float recoilKickUp = 0.06f;
    [SerializeField] private float recoilKickSide = 0.015f;
    [SerializeField] private float recoilPitch = 4f;
    [SerializeField] private float recoilRecovery = 14f;

    private Vector3 baseLocalPosition;
    private Quaternion baseLocalRotation;
    private Vector3 bobOffset;
    private Vector3 recoilOffset;
    private Vector3 recoilEuler;
    private CharacterController characterController;
    private DashSkill dashSkill;

    void Awake()
    {
        baseLocalPosition = transform.localPosition;
        baseLocalRotation = transform.localRotation;
        characterController = GetComponentInParent<CharacterController>();
        dashSkill = GetComponentInParent<DashSkill>();
    }

    void LateUpdate()
    {
        UpdateBob();
        ApplyTransform();
    }

    void UpdateBob()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        bool isMoving = Mathf.Abs(moveX) > 0.01f || Mathf.Abs(moveZ) > 0.01f;

        if (dashSkill != null && dashSkill.IsDashing)
            isMoving = false;

        bool grounded = characterController == null || characterController.isGrounded;

        Vector3 targetBob = Vector3.zero;
        if (isMoving && grounded)
        {
            float t = Time.time * bobFrequency;
            targetBob.y = Mathf.Sin(t * 2f) * bobVerticalAmount;
            targetBob.x = Mathf.Sin(t) * bobHorizontalAmount;
        }

        bobOffset = Vector3.Lerp(bobOffset, targetBob, Time.deltaTime * bobSmoothing);
    }

    void ApplyTransform()
    {
        float recovery = recoilRecovery * Time.deltaTime;
        recoilOffset = Vector3.Lerp(recoilOffset, Vector3.zero, recovery);
        recoilEuler = Vector3.Lerp(recoilEuler, Vector3.zero, recovery);

        transform.localPosition = baseLocalPosition + bobOffset + recoilOffset;
        transform.localRotation = baseLocalRotation * Quaternion.Euler(recoilEuler);
    }

    public void ApplyRecoil()
    {
        recoilOffset += new Vector3(
            Random.Range(-recoilKickSide, recoilKickSide),
            recoilKickUp,
            -recoilKickBack
        );

        recoilEuler += new Vector3(
            -recoilPitch,
            Random.Range(-1.2f, 1.2f),
            Random.Range(-0.6f, 0.6f)
        );
    }
}
