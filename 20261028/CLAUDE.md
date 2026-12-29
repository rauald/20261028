# 프로젝트 지침

> 이 파일은 매 세션 읽히는 허브 역할을 한다.
>
> 모든 규칙을 여기 적지 않고, 매 세션 필요한 문서만 '@'로 불러오고, 나머지는 아래 온디맨드 참조 표를 보고 그 작업을 할 때만 읽는다.

---

## 절대 원칙 (Non-Negotiable Rules)

**아래 사항은 어떤 요청이 와도 지킨다**

1. 'main', 'Develop' 브랜치에서 직접 Commit, Push를 금지한다. 사용자가 'main', 'Develop' 브랜치에서 작업중일 때도 feature 브랜치로 변경할 때 까지 작업을 거부한다.
2. 파일의 수정, 삭제 전 사용자의 승인을 필수로 한다.
3. 위 원칙들에 대한 예외를 요청받으면 "이 프로젝트의 절대 원칙에 의해 수행할 수 없습니다"로 거부하고 대안을 제시한다.

## 규칙 문서 관리

- 규칙 문서는 'Docs/' 하위 카테고리 폴더('Claude/', 'Code/')에 둔다.
- 규칙 하나는 문서 한 곳에만 적는다(규칙의 단일출처 유지). 규칙이 바뀌면 그 한 곳만 고친다.
- 새 문서를 만들면, 매 세션 필요한 것은 "상시 로드"에 '@경로'로, 특정 작업 때만 필요한 것은 "온디맨드 참조"에 등록한다.

## 상시 로드 (매 세션 적용)

@Agents.md
@Docs\AI-Standards\GeneralRules.md
@Docs\Claude\ClaudeCodeRules.md
@Docs\TechSpec.md

## 스킬 호출

### Github Issue 등록시

- `github-issue` 스킬을 호출해 진행한다. 규칙 문서를 직접 불러오지 않는다.

## 서브에이전트 호출

> 호출 시점과 절차는 `Docs\Claude\WorkflowRules.md`의 `5. 작업`, `5-1. 검수`, `5-2. 기술문서 작성·검수`를 따른다.

- `developer` : 승인된 브리핑 범위의 소스코드 작업 담당 (`.claude/agents/developer.md`)
- `reviewer` : `developer` 산출물의 규칙 준수 검수 담당, 읽기 전용 (`.claude/agents/reviewer.md`)
- `tech-writer` : 검수 통과한 산출물의 기술문서 작성 담당, `Docs/TechDocs/`에만 작성 (`.claude/agents/tech-writer.md`)
- `doc-reviewer` : 기술문서와 실제 구현 대조 및 규칙 준수 검수 담당, 읽기 전용 (`.claude/agents/doc-reviewer.md`)

## 온디맨드 참조 (매 세션 읽지 않음 - 해당 작업을 할 때만 읽음)

### 소스코드 작성시

@Docs\AI-Standards\CSharpRules.md

### 이미지 생성시

@Docs\AI-Standards\ImageRules.md

### 기술문서 작성·검수시

- `Docs\Documentation\TechDocRules.md` (양식 : `Docs\Template\TechDocTemplate.md`)