# 플레이어 이동

## 개요

- 관련 이슈 : 없음
- 목적
  - 키보드(WASD, 방향키)나 게임패드 입력으로 플레이어를 바닥 평면(XZ)에서 움직인다.
  - 플레이어가 움직이는 방향을 바라보도록 천천히 회전시킨다.
  - 입력을 읽는 역할과 움직이는 역할을 서로 다른 스크립트로 나눈다.

## 구성 파일

| 경로 | 역할 |
| --- | --- |
| `Assets/02_Scripts/Player/PlayerInputReader.cs` | `Move` 액션 값을 읽어 `PlayerMover`에 전달 (입력 담당) |
| `Assets/02_Scripts/Player/PlayerMover.cs` | 전달받은 입력으로 `CharacterController`를 이동·회전 (동작 담당) |
| `Assets/InputSystem_Actions.inputactions` | `Player/Move` 액션(`Vector2`) 정의. WASD, 방향키, 게임패드 바인딩 포함 |

## 클래스 구조

### PlayerInputReader

- 상속 / 구현 : `MonoBehaviour`
- 필수 컴포넌트 : `[RequireComponent(typeof(PlayerMover))]` (같은 오브젝트에 `PlayerMover`가 자동으로 붙음)
- 인스펙터 노출 필드

| 필드명 | 타입 | 용도 |
| --- | --- | --- |
| `_moveActionReference` | `InputActionReference` | 읽어 올 `Player/Move` 액션을 Inspector에서 연결 |

- 내부 필드 (Inspector 비노출)
  - `_playerMover` (`PlayerMover`) : `Awake`에서 찾아 둔(캐싱) 이동 담당 컴포넌트

- 주요 메서드

| 시그니처 | 역할 |
| --- | --- |
| `private void Awake()` | 같은 오브젝트의 `PlayerMover`를 찾아 저장 |
| `private void OnEnable()` | `Move` 액션을 켜서(`Enable`) 입력을 받을 수 있게 함 |
| `private void OnDisable()` | `Move` 액션을 꺼서(`Disable`) 입력을 받지 않게 함 |
| `private void Update()` | 매 프레임 `Move` 값(`Vector2`)을 읽어 `PlayerMover.SetMoveInput`에 전달 |

### PlayerMover

- 상속 / 구현 : `MonoBehaviour`
- 필수 컴포넌트 : `[RequireComponent(typeof(CharacterController))]`
- 인스펙터 노출 필드

| 필드명 | 타입 | 용도 |
| --- | --- | --- |
| `_moveSpeed` | `float` | 초당 이동 거리 (기본값 `5`) |
| `_rotationSpeed` | `float` | 초당 회전 각도, 단위 도 (기본값 `720`) |

- 내부 필드 (Inspector 비노출)
  - `_characterController` (`CharacterController`) : `Awake`에서 캐싱한 이동용 컴포넌트
  - `_moveInput` (`Vector2`) : `PlayerInputReader`가 마지막으로 넘겨준 입력 값

- 주요 메서드

| 시그니처 | 역할 |
| --- | --- |
| `private void Awake()` | 같은 오브젝트의 `CharacterController`를 찾아 저장 |
| `public void SetMoveInput(Vector2 MoveInput)` | 입력 담당 스크립트가 호출해 최신 입력 값을 저장 |
| `private void Update()` | 저장된 입력으로 이동하고, 입력이 있을 때만 이동 방향으로 회전 |

```mermaid
classDiagram
    class MonoBehaviour
    class PlayerInputReader {
        -InputActionReference _moveActionReference
        -PlayerMover _playerMover
        -Awake()
        -OnEnable()
        -OnDisable()
        -Update()
    }
    class PlayerMover {
        -float _moveSpeed
        -float _rotationSpeed
        -CharacterController _characterController
        -Vector2 _moveInput
        -Awake()
        +SetMoveInput(Vector2 MoveInput)
        -Update()
    }
    MonoBehaviour <|-- PlayerInputReader
    MonoBehaviour <|-- PlayerMover
    PlayerInputReader --> PlayerMover : SetMoveInput 호출
    PlayerInputReader --> InputActionReference : Move 값 읽기
    PlayerMover --> CharacterController : Move 호출
```

## 동작 흐름

1. `Awake` : `PlayerInputReader`는 `PlayerMover`를, `PlayerMover`는 `CharacterController`를 찾아 저장한다.
2. `OnEnable` : `PlayerInputReader`가 `_moveActionReference`의 액션을 `Enable()` 한다.
3. `Update` (`PlayerInputReader`) : `Move` 액션의 현재 값(`Vector2`)을 읽어 `PlayerMover.SetMoveInput`으로 넘긴다.
4. `Update` (`PlayerMover`) : 입력의 `x`는 월드 X축(좌우), `y`는 월드 Z축(앞뒤)으로 바꿔 이동 방향을 만든다. 높이(Y)는 사용하지 않는다.
5. `PlayerMover`가 `CharacterController.Move`를 호출해 플레이어를 움직인다. 이동량에 `_moveSpeed`와 `Time.deltaTime`이 반영된다.
6. 입력이 없으면 회전하지 않고 마지막 방향을 유지한다.
7. 입력이 있으면 `Quaternion.LookRotation`으로 목표 방향을 구하고, `Quaternion.RotateTowards`로 `_rotationSpeed`만큼씩 그 방향으로 돌린다.
8. `OnDisable` : 스크립트가 꺼지면 `PlayerInputReader`가 액션을 `Disable()` 한다.

```mermaid
sequenceDiagram
    participant Input as Move 액션 (InputActionReference)
    participant Reader as PlayerInputReader
    participant Mover as PlayerMover
    participant CC as CharacterController

    Note over Reader,Mover: Awake - 컴포넌트 캐싱
    Reader->>Input: OnEnable - Enable()
    loop 매 프레임 (Update)
        Reader->>Input: ReadValue<Vector2>()
        Input-->>Reader: 입력 값
        Reader->>Mover: SetMoveInput(입력 값)
        Mover->>CC: Move(이동량)
        alt 입력 있음
            Mover->>Mover: 이동 방향으로 회전
        else 입력 없음
            Mover->>Mover: 회전 유지
        end
    end
    Reader->>Input: OnDisable - Disable()
```

## 의존성

- 패키지 : `com.unity.inputsystem` (1.18.0, developer 완료 보고 기준)
- `Docs/TechSpec.md` > `유저 입력 시스템`
  - 새 Input System 사용, `InputActionReference`로 액션 참조
  - `OnEnable`에서 `Enable()`, `OnDisable`에서 `Disable()` 호출
- 에셋 : `Assets/InputSystem_Actions.inputactions`의 `Player/Move` 액션
- 컴포넌트 : `CharacterController` (`PlayerMover`의 필수 컴포넌트)
- 에디터 작업 (사용자 수행)
  - Player 오브젝트를 씬에 배치하고 `PlayerInputReader`를 부착한다. (`PlayerMover`, `CharacterController`는 `RequireComponent`로 함께 붙는다.)
  - Inspector에서 `_moveActionReference`에 `Player/Move` 액션을 연결한다.
  - 연결하지 않으면 `OnEnable`에서 `NullReferenceException`이 발생한다. (null 처리 없음)

## 기획 연결

- `Docs/GameDesign.md` > `3. 조작` > `이동`
  - 해당 항목은 비어 있다. 구현 방식(`CharacterController` 사용, 기존 `Move` 액션 사용, 이동 방향으로 회전)은 구현 브리핑 단계의 사용자 답변을 기준으로 했다.
  - 기획 문서에 반영되지 않은 상태이므로, 기획 문서 갱신 여부는 사용자 확인이 필요하다.

## 미정 / 가정 사항

- 가정 : 이동 방향은 월드 축 기준이다. (W = +Z) 카메라 기준 이동은 포함하지 않았다.
- 가정 : 중력은 적용하지 않는다. 플레이어는 높이(Y) 방향으로 움직이지 않는다.
- 미정 : 이동 속도(`_moveSpeed = 5`), 회전 속도(`_rotationSpeed = 720`)는 기획에 정해진 값이 아닌 임시 기본값이다.
- 미검증 : WASD 바인딩이 `Dpad` 컴포지트라 대각선 입력이 정규화될 가능성이 높으나 확인하지 않았다. 게임패드 스틱 입력에 대한 별도 정규화 처리는 없다.
- 미검증 : 컴파일, 플레이 동작, `.meta` 파일 생성.

## 변경 이력

| 날짜 | 관련 이슈 | 변경 내용 |
| --- | --- | --- |
| 2026-11-04 | 없음 | 문서 생성 |
