using UnityEngine;
using UnityEngine.InputSystem;

// 플레이어의 이동 입력(Move 액션)을 읽어서 PlayerMover에 전달하는 스크립트
// 입력 처리만 담당하고, 실제 이동은 PlayerMover가 담당한다. (입력과 게임 동작 분리)
[RequireComponent(typeof(PlayerMover))]
public class PlayerInputReader : MonoBehaviour
{
    // Inspector에서 Player/Move 액션을 연결한다.
    [SerializeField] private InputActionReference _moveActionReference;

    private PlayerMover _playerMover;

    private void Awake()
    {
        // 같은 오브젝트에 붙어 있는 PlayerMover를 미리 찾아 둔다. (캐싱)
        _playerMover = GetComponent<PlayerMover>();
    }

    private void OnEnable()
    {
        // 액션은 Enable()을 해야 입력 값을 받을 수 있다.
        _moveActionReference.action.Enable();
    }

    private void OnDisable()
    {
        // 스크립트가 꺼지면 액션도 꺼서 입력을 받지 않게 한다.
        _moveActionReference.action.Disable();
    }

    private void Update()
    {
        // 매 프레임 Move 액션의 현재 값(Vector2)을 읽어 이동 담당에게 넘긴다.
        Vector2 moveInput = _moveActionReference.action.ReadValue<Vector2>();
        _playerMover.SetMoveInput(moveInput);
    }
}
