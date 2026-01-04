using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5.0f;
    public float flySpeed = 10.0f;
    public float runMultiplier = 1.5f; // 뛰기(Shift) 배율
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Look Settings")]
    public float mouseSensitivity = 2.0f;
    public Transform cameraTransform; // 1인칭 카메라

    [Header("Keybindings")]
    public KeyCode flyToggleKey = KeyCode.F; // 비행 모드 전환 키

    // 내부 변수
    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    private bool isFlying = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // 마우스 커서 숨기기 및 고정
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
    }

    // 1. 마우스 시점 처리
    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 위아래 90도 제한

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    // 2. 이동 및 비행 로직 처리
    void HandleMovement()
    {
        // 비행 모드 토글 (F키)
        if (Input.GetKeyDown(flyToggleKey))
        {
            isFlying = !isFlying;
            velocity = Vector3.zero; // 모드 전환 시 관성 초기화
        }

        // 입력 받기
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 현재 속도 결정 (Shift 누르면 달리기)
        float currentSpeed = isFlying ? flySpeed : walkSpeed;
        if (Input.GetKey(KeyCode.LeftShift) && !isFlying) // 땅에서 달리기
        {
            currentSpeed *= runMultiplier;
        }
        else if (Input.GetKey(KeyCode.LeftControl) && isFlying) // 비행 중 가속
        {
            currentSpeed *= runMultiplier;
        }

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // --- 비행 상태에 따른 로직 분기 ---
        if (isFlying)
        {
            // 비행 중: 중력 무시, Space로 상승, Shift로 하강
            Vector3 flyMove = Vector3.zero;

            if (Input.GetKey(KeyCode.Space)) flyMove.y += 1;
            if (Input.GetKey(KeyCode.LeftShift)) flyMove.y -= 1;

            controller.Move(flyMove * flySpeed * Time.deltaTime);
            velocity.y = 0; // 중력 누적 방지
        }
        else
        {
            // 걷는 중: 중력 적용 및 점프
            if (controller.isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // 바닥에 붙어있도록 약간의 하방 힘 유지
            }

            if (Input.GetButtonDown("Jump") && controller.isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}