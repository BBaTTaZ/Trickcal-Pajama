# Trickal: Pajama

Unity 6.3 LTS 기반의 비공식·비상업 팬메이드 3D 아레나 프로젝트입니다. 현재는 M0 개발 기반을 구성하는 단계입니다.

## 시작하기

필요한 환경:

- Unity `6000.3.19f1` (Universal 3D / URP)
- Git
- Git LFS

```sh
git lfs install
git clone https://github.com/BBaTTaZ/Trickcal-Pajama.git
```

Unity Hub에서 저장소의 `game/` 폴더를 엽니다. Unity 버전은 `game/ProjectSettings/ProjectVersion.txt`를 기준으로 맞춥니다.

Web 또는 Linux Dedicated Server 빌드를 담당한다면 Unity Hub에서 해당 Build Support 모듈도 설치해야 합니다.

## 프로젝트 구조

```text
game/Assets/_Project/
├── Core/       # Unity에 의존하지 않는 게임 규칙
├── Protocol/   # 클라이언트·서버 메시지 계약
├── Client/     # 입력, 카메라, UI와 화면 표현
├── Server/     # NGO 기반 Unity Dedicated Server
├── Content/    # 프리팹, 재질, 오디오와 설정 에셋
├── Scenes/     # 실행 및 검증 씬
├── Tests/      # EditMode·PlayMode 테스트
└── Editor/     # Unity Editor 전용 도구
```

실시간 매치는 Netcode for GameObjects(NGO) 기반 Unity Dedicated Server가 담당합니다. 계정·인벤토리 등의 메타 백엔드는 이후 별도 ASP.NET Core 서비스로 분리하며, 공통 게임 규칙은 Unity에 의존하지 않는 `TrickalPajama.Core`에 둡니다.

## 문서

- [에셋 제작·적용 가이드](docs/asset-production-guide.md)

## 현재 기준

- Product Name: `Trickal: Pajama`
- Company Name: `BBaTTaZ`
- 첫 검증 씬: `FlightSandbox`
- 직렬화: Force Text
- 버전 관리: Visible Meta Files
- Color Space: Linear
- Input: Input System Package (New)
- HDR: Off

`Assets/`, `Packages/`, `ProjectSettings/`와 모든 `.meta` 파일은 Git으로 관리합니다. `Library/`, `Logs/`, `UserSettings/`와 빌드 결과는 커밋하지 않습니다.

대형 에셋 추적 규칙은 `.gitattributes`에 있습니다. 첫 대형 에셋을 추가하기 전에 Git LFS가 설치되어 있는지 확인합니다.

## 고지

이 프로젝트는 원작 및 권리자와 무관한 팬메이드 프로젝트입니다. 자세한 내용은 [NOTICE.md](NOTICE.md)를 확인하세요.
