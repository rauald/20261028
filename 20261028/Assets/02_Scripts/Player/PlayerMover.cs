using UnityEngine;

// 전달받은 입력 값으로 CharacterController를 움직이고, 이동 방향을 바라보게 회전시키는 스크립트
[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    // 초당 이동 거리
    [SerializeField] private float _moveSpeed = 5f;

    // 초당 회전 각도(도)
    [SerializeField] private float _rotationSpeed = 720f;

    private CharacterController _characterController;

    // PlayerInputReader가 넘겨준 최신 입력 값
    private Vector2 _moveInput;

    private void Awake()
    {
        // 같은 오브젝트의 CharacterController를 미리 찾아 둔다. (캐싱)
        _characterController = GetComponent<CharacterController>();
    }

    // 입력 담당 스크립트가 호출해서 이동 입력 값을 전달한다.
    public void SetMoveInput(Vector2 MoveInput)
    {
        _moveInput = MoveInput;
    }

    private void Update()
    {
        // 입력의 x는 월드 X축(좌우), y는 월드 Z축(앞뒤)으로 바꾼다. Y축(높이)은 0으로 두어 XZ 평면만 움직인다.
        Vector3 moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);

        // Time.deltaTime을 곱해 프레임 속도와 관계없이 같은 속도로 움직이게 한다.
        _characterController.Move(moveDirection * _moveSpeed * Time.deltaTime);

        // 입력이 없으면 회전하지 않고 마지막으로 바라보던 방향을 유지한다.
        if (moveDirection == Vector3.zero)
            return;

        // 이동 방향을 바라보는 회전 값을 구하고, 현재 회전에서 그 방향으로 조금씩 돌린다.
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}
