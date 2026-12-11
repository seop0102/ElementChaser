# Element Chaser

**운과 전략, 협동을 결합한 실시간 4인 멀티플레이 술래잡기 게임**

<img width="2027" height="776" alt="ElementChaserLogo" src="https://github.com/user-attachments/assets/097cd4cc-d8e3-4b45-b13a-ca6045835da2" />


## 1. 프로젝트 소개

Element Chaser는 원소 기반의 맵과 슬롯 시스템을 활용한 1 vs 3 실시간 멀티플레이 술래잡기 게임입니다.

플레이어는 술래(악마)와 도망자(천사)로 나뉘며 슬롯을 통해 획득한 원소로 이동 경로를 확보하고 다양한 아이템을 활용하여 위기에서 벗어날 수 있습니다.

| 구분 | 내용 |
|---|---|
| 프로젝트명 | Element Chaser |
| 장르 | 비대칭 멀티플레이, 술래잡기, 전략 |
| 플레이 인원 | 4인 (술래 1명, 도망자 3명) |
| 예상 플레이 시간 | 10분 |
| 개발 엔진 | Unity |
| 지원 플랫폼 | Windows PC|
| 네트워크 | Steam 기반 멀티플레이 |
| 개발 인원 | 5명 |
| 개발 기간 | 2026년 9월 ~ 12월 |
| 소속 | 국민대학교 소프트웨어학부 |

## 2. 게임 소개

### 핵심 재미 요소

- **비대칭 멀티플레이:** 술래 1명과 도망자 3명이 서로 다른 목표를 가지고 경쟁합니다. (술래 - 모두 포획, 도망자 - 제한 시간 내 생존)
- **원소 기반 맵:** 각 원소 타일에 대응하는 원소를 사용하여 이동 경로를 확보할 수 있습니다.
- **슬롯 시스템:** 슬롯 결과에 따라 원소 또는 아이템을 획득합니다.
- **전략적 자원 관리:** 제한된 인벤토리 공간에서 상황에 맞는 원소와 아이템을 선택해야 합니다.
- **협동 및 구출:** 도망자는 팀원과 협력하여 술래의 추격을 피하고 감옥에 갇힌 팀원을 구출할 수 있습니다.
- **맵 투표:** 게임 시작 전 플레이어의 투표를 통해 플레이할 맵을 결정합니다.

### 게임 진행 방식

1. 호스트가 Steam 멀티플레이 방 생성
2. Steam 친구 초대를 통해 총 4명의 플레이어 접속
3. 모든 플레이어의 맵 투표 진행
4. 투표 결과에 따라 맵 결정
5. 술래와 도망자 역할 배정
6. 슬롯을 통해 원소 및 아이템을 획득하며 게임 진행
7. 승리 조건 충족 시 게임이 종료되고 결과 화면이 표시됨

### 승리 조건

- 술래: 도망자를 추격하여 뿅망치로 때려서 전원 감옥에 가두기
- 도망자: 술래의 추격을 피하고 팀원과 협력하여 생존하기

## 3. 게임 플레이 영상 및 스크린샷

### 시연 영상

- 전체 게임 플레이 영상: [YouTube 게임 플레이 영상](https://www.youtube.com/watch?v=31ZcTo4QWwM)
  
### 게임 스크린샷

| 메인 메뉴 | 멀티플레이 로비 |
|---|---|
| <img src="https://github.com/user-attachments/assets/df09649b-b137-4a70-be00-27c8871d3d32" width="450"/> | <img src="https://github.com/user-attachments/assets/d26ed91f-6a02-4e62-84da-d9a0c9822d01" width="450"/> |

| 맵 투표 | 인게임 플레이 |
|---|---|
| <img src="https://github.com/user-attachments/assets/bc6c8807-5c3f-4094-a680-8f214ae68c37" width="450"/> | <img src="https://github.com/user-attachments/assets/e288fdbc-e21d-477a-963b-34c1722a8ef4" width="450"/> |

| 아이템 및 슬롯 | 게임 결과 |
|---|---|
| <img src="https://github.com/user-attachments/assets/978ccfef-15e5-493b-9057-f3a4ec662dd8" width="450"/> | <img src="https://github.com/user-attachments/assets/8de15fd1-f1f1-4231-86ce-8d602e73b1e0" width="450"/> |
## 4. 다운로드 및 배포

| 플랫폼 | 배포 현황 | 링크 |
|---|---|---|
| GitHub Releases | 테스트 빌드 배포 완료 | [다운로드](https://github.com/seop0102/ElementChaser/releases) |
| Steam | 개발자 심사 대기 | 추후 추가 |

### 현재 빌드 실행 방법

1. [GitHub Releases](https://github.com/seop0102/ElementChaser/releases)에서 게임 빌드를 다운로드합니다.
2. 다운로드한 압축파일을 해제합니다.
3. Steam 클라이언트를 실행하고 로그인합니다.
4. Steam 라이브러리 좌측 하단의 **게임 추가 → 외부 게임 추가**를 선택합니다.
5. **찾아보기**를 클릭하여 압축 해제한 폴더 내 게임 실행 파일(.exe)을 선택합니다.
6. **선택한 프로그램 추가**를 클릭하여 Steam 라이브러리에 게임을 등록합니다.
7. Steam 라이브러리에서 Element Chaser를 선택하고 **플레이** 버튼을 클릭합니다.
8. Create Room 버튼을 통해 멀티플레이 방을 생성합니다.
9. Invite 버튼을 통해 Steam 친구를 초대합니다.
10. 총 4명의 플레이어가 접속하여 활성화 된 Start 버튼을 클릭하여 게임을 시작합니다.

※ 모든 플레이어는 동일한 버전의 게임 빌드를 사용해야 합니다.
※ Steam 멀티플레이를 위해 Steam 계정, Steam 클라이언트 및 인터넷 연결이 필요합니다.
※ 현재 Steam 정식 출시 준비 중이며, 정식 출시 이후에는 Steam 스토어를 통해 직접 다운로드 및 실행할 수 있도록 제공할 예정입니다.

> **주의:** Steam에 로그인하지 않았거나 오프라인 상태인 경우 Create Room 버튼을 사용할 수 없습니다.

## 5. 개발 환경 및 기술 스택

### 개발 환경

| 구분 | 기술 |
|---|---|
| Game Engine | Unity 6000.6.3f1 |
| Programming Language | C# |
| Target Platform | Windows |
| Version Control | Git, GitHub |
| Project Management | Notion |
| UI Framework | Unity Canvas, TextMeshPro |
| Audio System | Unity AudioMixer |

### 네트워크 기술

| 라이브러리 | 활용 목적 |
|---|---|
| Mirror | Host/Client 관리, 네트워크 객체 관리 및 데이터 동기화 |
| Steamworks.NET | Steam API 연동, 로비 생성, 사용자 정보 조회 및 친구 초대 |
| FizzySteamworks | Steam 네트워크 기반 Mirror Transport |
| Steam Overlay | 게임 내 Steam 친구 초대 인터페이스 제공 |

### 디자인 및 리소스

| 도구 | 활용 목적 |
|---|---|
| ChatGPT | 게임 로고, UI 배경 및 버튼 이미지 생성 |
| 메이플스토리 서체 | 게임 내 UI 텍스트 표현 |

## 6. 시스템 아키텍처

### 네트워크 아키텍처

별도의 전용 서버 없이 호스트 플레이어가 서버 역할을 수행하는 Listen Server 구조를 채택하였습니다.
Mirror의 네트워크 관리 기능과 Steamworks.NET, FizzySteamworks를 연동하여 Steam 계정 기반의 P2P 멀티플레이 환경을 구축하였습니다.
- Host 1명 및 Client 3명으로 구성
- Steam ID 기반 네트워크 연결
- Steam 로비 및 Mirror 연결 상태 연동
- 서버 중심의 게임 상태 관리
- Command 및 SyncVar 기반 데이터 동기화
<img width="1579" height="996" alt="스팀 멀티플레이 네트워크 구조도" src="https://github.com/user-attachments/assets/5f22f02f-456c-46a2-8e35-13412cab712e" />



### 게임 진행 및 씬 전환

```mermaid
flowchart TD
    A[Main Menu] --> B[Lobby Panel]
    B --> C[ChooseMap Scene]
    C --> D[GameScene]
    D --> E[Result Panel]
    E --> A
```

서버에서 게임 진행 상태 및 씬 전환을 관리하며, 맵 투표 결과와 맵 생성에 필요한 데이터를 동기화하여 모든 플레이어가 동일한 게임 환경에서 플레이할 수 있도록 구성하였습니다.

## 7. 주요 시스템 구현

### 7.1 Steam 멀티플레이 시스템

- Steam 친구 전용 로비 생성
- Steam Overlay 기반 친구 초대
- 초대 수락 및 자동 접속
- Steam ID 및 닉네임 동기화
- 최대 4인 접속 제한
- 호스트 권한 및 게임 시작 조건 관리
- 네트워크 종료 및 재접속 처리
- 연결 실패 및 플레이어 이탈 예외 처리

### 7.2 캐릭터 시스템

- 플레이어 이동 및 조작
- 술래 및 도망자 역할 관리
- 캐릭터 체력 및 피격 처리
- 캐릭터 상태 및 애니메이션 관리
- 감옥 및 생존 상태 처리

### 7.3 원소 및 맵 시스템

- 원소 기반 타일 맵 구성
- 원소 사용에 따른 이동 경로 확보
- 원소 간 상호작용 및 조합
- 맵 투표 및 맵 선정
- 맵 인덱스 및 생성 Seed 동기화

### 7.4 슬롯 및 인벤토리 시스템

- 3초 간격으로 슬롯 자동 회전
- 동일한 원소 3개 일치 시 해당 원소 획득
- 슬롯 조합에 따른 아이템 획득
- 슬롯 결과 판정 및 보상 처리
- 인벤토리 3칸 관리
- 원소 및 아이템 사용 처리

### 7.5 아이템 시스템

- 아이템 조합 데이터 관리
- 아이템 사용 및 효과 처리
- 공통 투척 시스템
- 아이템 모델 및 사용 연출
- 랜덤 힐팩 시스템
- 멀티플레이 아이템 동기화

### 7.6 UI/UX 시스템

- 메인 메뉴 및 멀티플레이 로비
- 맵 투표 및 타이머 UI
- 플레이어 체력 및 상태 UI
- 게임 결과 화면
- ESC 메뉴 및 확인 팝업
- 네트워크 연결 상태 안내
- 게임 데이터 기반 UI 갱신

### 7.7 환경설정 시스템

- 사용자 환경의 지원 해상도 조회
- HashSet 기반 중복 해상도 제거
- 전체 화면 및 창 모드 전환
- AudioMixer 기반 BGM 및 SFX 음량 조절
- PlayerPrefs 기반 음량 설정 저장
- 메인 메뉴 및 인게임 환경설정 연동

## 8. 게임 조작법

| 입력 | 기능 |
|---|---|
| W, A, S, D | 이동 |
| Mouse | 시점 이동 |
| ESC | 게임 메뉴 |
| Left Click | 공격 |
| Left Shift | 달리기 |
| E | 아이템 사용 |
| R | 감옥 구출 |
| ~ | 인게임 중 메뉴화면 |

## 9. Unity 프로젝트 실행 방법

### 사전 준비

- Unity Hub
- Unity Editor 6000.6.3f1
- Steam 클라이언트
- Steam 계정
- Git
- 인터넷 연결

### Unity 프로젝트 실행

1. GitHub Repository에서 프로젝트를 Clone하거나 Download ZIP을 통해 다운로드합니다.
2. Unity Hub에서 다운로드한 프로젝트 폴더를 추가합니다.
3. Unity Editor 6000.6.3f1 버전으로 프로젝트를 실행합니다.
4. 패키지 및 에셋 Import가 완료될 때까지 기다립니다.
5. Steam 클라이언트를 실행하고 로그인합니다.
6. 메인 메뉴 씬을 열고 Play 버튼을 클릭합니다.

### 멀티플레이 테스트

- 총 4개의 Steam 계정을 준비합니다.
- 각 플레이어가 동일한 버전의 게임을 실행합니다.
- 한 명의 플레이어가 호스트로 방을 생성합니다.
- 나머지 플레이어는 Steam 친구 초대를 통해 접속합니다.
- 4인 접속 완료 후 게임을 시작합니다.

### 실행 시 주의사항

- 게임 실행 전 Steam 클라이언트를 실행하고 로그인해야 합니다.
- Steam은 온라인 모드로 연결되어 있어야 합니다.
- Steam API 초기화 및 연결이 정상적으로 이루어지지 않을 경우 Create Room 버튼을 사용할 수 없습니다.
- 본 게임은 Steam 기반 멀티플레이 전용 게임으로, 오프라인 및 싱글플레이 모드를 지원하지 않습니다.
- 정상적인 게임 진행을 위해 서로 다른 Steam 계정 4개가 필요합니다.
- 모든 플레이어는 동일한 버전의 게임을 실행해야 합니다.
- 현재 Steam 테스트용 App ID(480)를 사용하고 있으며, 정식 출시 시 프로젝트 전용 App ID로 변경할 예정입니다.

## 10. 팀원 소개

국민대학교 소프트웨어학부 게임 소프트웨어 2조

김채현, 구자윤, 이준영, 권구형, 박지은

## 11. 에셋 및 라이선스

프로젝트 개발 과정에서 외부 라이브러리, 무료 및 유료 에셋, 자체 제작 리소스와 생성형 AI를 활용하였습니다.

### 외부 라이브러리

| 이름 | 비용 | 활용 목적 | 출처 |
|---|---|---|---|
| Mirror | 무료 | 멀티플레이 및 데이터 동기화 | [GitHub](https://github.com/MirrorNetworking/Mirror) |
| Steamworks.NET | 무료 | Steam API 연동 및 로비 관리 | [GitHub](https://github.com/rlabrecque/Steamworks.NET) |
| FizzySteamworks | 무료 | Steam 기반 네트워크 Transport | [GitHub](https://github.com/Chykary/FizzySteamworks) |
| TextMeshPro | 무료 | 게임 UI 텍스트 표현 | Unity Package |

### 외부 에셋

| 에셋명 | 무료/유료 | 실제 적용 및 활용 내용 | 출처 |
|---|---|---|---|
| Lowpoly Stickman Rigged | 무료 | 플레이어 캐릭터 3D 모델 | [CGTrader](https://www.cgtrader.com/free-3d-models/character/man/free-lowpoly-stickman-rigged-stickman-chibi) |
| Fab Animation Asset | 무료 | 캐릭터의 기본 이동 애니메이션 | [Fab](https://www.fab.com/listings/6c1ce1a7-51a5-4ed7-ba6c-de49dc25363c) |
| Horn Accessory | 무료 | 술래 캐릭터의 악마 뿔 장식 | [Sketchfab](https://sketchfab.com/3d-models/horn-accessory-4532c2f82f0d4760845c8fe4242e042c) |
| Customizable Angel Halo | 무료 | 도망자 캐릭터의 천사 링 장식 | [Sketchfab](https://sketchfab.com/3d-models/customizable-angel-halo-27db099725114b5db09a33ba0f1302b2) |
| Mixamo Animation | 무료 | 캐릭터 근접 공격 및 쓰러짐 애니메이션 | [Mixamo](https://www.mixamo.com/) |
| Particle Pack Starter Assets | 무료 | 연막 아이템의 파티클 효과 | [Unity Asset Store](https://assetstore.unity.com/packages/vfx/particles/particle-pack-starter-assets-127325) |
| Low Poly Prison Cage | 무료 | 도망자를 가두는 감옥의 3D 모델 | [Sketchfab](https://sketchfab.com/3d-models/low-poly-prison-cage-free-game-asset-133ab66f21de45f0848b2602e014a00f) |
| Kubikos Cube World | 유료 (무료 배포 기간 중 확보) | 게임 맵 및 환경 오브젝트 구성 | [Fab](https://www.fab.com/listings/7bbf72cf-03bd-458f-9a74-1ab85bd1f2e5?lang=ko) |
| 메이플스토리 서체 | 무료 | 게임 내 UI 및 안내 텍스트 표현 | 넥슨 공식 서체 배포 페이지 |

※ Kubikos Cube World는 현재 유료 에셋이지만 무료 배포 기간에 확보하여 프로젝트에 활용하였습니다.

### 자체 제작 및 AI 활용 리소스

| 리소스 | 제작 방식 | 실제 적용 및 활용 내용 |
|---|---|---|
| 게임 로고 | ChatGPT 이미지 생성 및 가공 | 게임 타이틀 및 프로젝트 대표 이미지 |
| UI 이미지 | 생성형 AI 활용 | 슬롯, 피격 효과 및 게임 UI 이미지 제작 |
| UI 버튼 | ChatGPT 이미지 생성 및 가공 | 메뉴 및 게임 내 인터페이스 구성 |
| 플레이 맵 이미지 | 생성형 AI 활용 | 게임 플레이용 맵 이미지 제작 |
| 씬 배경 | 생성형 AI 활용 | 메인 메뉴 및 게임 씬 배경 이미지 제작 |
| 아이템 모델 | 자체 제작 및 생성형 AI 활용 | 게임 내 아이템 3D 모델 제작 |
| 오디오 | 자체 제작 및 생성형 AI 활용 | 게임 상황별 BGM 및 효과음 제작 |
| 게임 UI | 자체 제작 및 생성형 AI 활용 | 게임 씬별 UI 구성 및 구현 |

### 저작권 및 에셋 이용 안내

- 외부 라이브러리 및 에셋의 저작권은 각 원저작자에게 있습니다.
- 외부 리소스는 각 제공처의 라이선스 및 이용 조건을 따릅니다.
- 자체 제작 리소스와 생성형 AI를 활용한 리소스는 프로젝트의 기획 및 디자인에 맞게 제작하거나 가공하였습니다.
- 외부 에셋의 이용 및 재배포는 해당 에셋의 라이선스에서 허용하는 범위를 따릅니다.

## 12. 테스트 및 품질 검증

실제 Steam 계정을 활용한 4인 멀티플레이 테스트를 진행하였습니다.

| 테스트 항목 | 검증 내용 |
|---|---|
| 4인 동시 접속 | 호스트 및 클라이언트 연결 |
| 친구 초대 | Steam Overlay 초대 및 수락 |
| 정원 초과 | 5번째 플레이어 접속 제한 |
| 반복 접속 | 로비 퇴장 및 재입장 |
| 호스트 종료 | 클라이언트 연결 해제 및 복귀 |
| 게임 중 이탈 | 플레이어 이탈 예외 처리 |
| 게임 종료 | 네트워크 초기화 및 방 재생성 |
| 맵 동기화 | 플레이어 간 동일한 맵 정보 적용 |
| 환경설정 | 화면 및 오디오 설정 기능 |

## 13. 개발 및 업데이트 이력

| 기간 | 주요 개발 내용 |
|---|---|
| 2026.09 | 게임 기획 및 팀 구성 |
| 2026.10 | 핵심 게임 시스템 개발 |
| 2026.11 | Steam 멀티플레이 연동 및 시스템 통합 |
| 2026.12 | 통합 테스트, 버그 수정 및 최종 결과물 제작 |

## 14. 향후 개선 방향

- 네트워크 연결 안정성 및 예외 처리 개선
- 게임 밸런스 및 슬롯 확률 조정
- 신규 맵 및 아이템 추가
- 사용자 피드백 기반 UI/UX 개선
- 게임 최적화 및 다양한 PC 환경 테스트
- Steam 정식 출시 및 지속적인 업데이트

## 15. 프로젝트 관련 링크

- **GitHub Repository:** [Element Chaser](https://github.com/seop0102/ElementChaser)
- **팀 Notion:** [Element Chaser 프로젝트 Notion](https://app.notion.com/p/2026-2-_ElementChaser_-2-763dba1b9c0d823daf3801748bb0f5ea?source=copy_link)
- **최종 프로젝트 보고서:** [프로젝트 최종 보고서](https://canva.link/vjpxr0ktp3dai6m)
- **시연 영상:** [YouTube 게임 플레이 영상](https://www.youtube.com/watch?v=31ZcTo4QWwM)

## 16. 저작권 및 라이선스

본 프로젝트는 국민대학교 소프트웨어학부의 팀 프로젝트로 개발되었습니다.

프로젝트의 자체 제작 코드 및 리소스에 대한 이용 조건은 팀 내부의 합의에 따라 결정됩니다. 외부 라이브러리 및 에셋은 각각의 라이선스를 따릅니다.

Copyright © 2026 Element Chaser Team.
