# 에셋 제작·적용 가이드

> [!IMPORTANT]
> **이 문서를 다시 사용할 때의 지침**
>
> 1. 문서 내용을 그대로 실행하기 전에 에피드게임즈 2차 창작 가이드, 생성형 AI 모델, 요금제와 라이선스를 **현재 날짜 기준 공식 출처로 다시 검색**한다.
> 2. 이 문서보다 더 효율적·안전하거나 저렴한 방법이 확인되면 기존 방식을 답습하지 말고, 달라진 내용과 근거를 사용자에게 먼저 설명한다.
> 3. 사용자와 방향을 합의한 뒤 확인된 최신 내용으로 이 문서를 갱신한다.

- 문서 기준일: 2026-07-13
- 프로젝트 단계: M0 개발 기반
- 관련 고지: [NOTICE.md](../NOTICE.md)

## 결론

최종 이미지와 음원은 지금 급하지 않다. M0에서는 프로젝트 재현과 빈 빌드, M1에서는 구면 비행·카메라·발사·충돌 검증이 우선이다. 회색 프리미티브와 임시 효과음으로 기능을 먼저 검증하고, 게임 규칙과 프리팹 루트를 유지한 채 나중에 `VisualRoot`와 오디오 클립만 교체한다.

지금 하지 않는 것:

- 최종 캐릭터 일러스트와 3D 모델
- 전체 OST와 캐릭터 음성
- Spine, Addressables, 커스텀 셰이더 도입
- 원작 이미지·음원 추출 및 공개 저장소 추가
- 사용하지 않을 에셋 폴더와 파이프라인 선행 구축

## 이미지가 나중에 교체될 수 있는 구조

게임 로직과 보이는 부분을 같은 GameObject에 몰아넣지 않는다.

```text
PlayerRoot  [Components: Collider, Movement, Network]
└── VisualRoot
    ├── BodyMesh
    └── FaceSprite 또는 FaceQuad
```

- `PlayerRoot`: 위치, 충돌, 네트워크 ID와 게임 상태를 유지한다.
- `VisualRoot`: 임시 캡슐·구 또는 최종 캐릭터 표현만 가진다.
- 최종 에셋이 준비되면 `VisualRoot` 아래 오브젝트만 교체한다.
- 집과 투사체도 동일하게 `Root + VisualRoot` 경계를 사용한다.

이 구조라면 서버·이동·충돌 코드를 다시 작성하지 않고 외형만 바꿀 수 있다.

## Unity에 이미지를 적용하는 가장 단순한 방법

프로젝트의 3D 행성과 2D 표정 방향에는 **3D 몸체 + 2D 얼굴** 조합이 가장 작고 안전하다.

### 1. 이미지 준비

- 배경을 제거한 투명 PNG로 내보낸다.
- 최종 크기보다 지나치게 큰 원본을 넣지 않는다.
- UI가 아닌 월드 오브젝트라면 축소 시 깨지지 않도록 적당한 여백을 둔다.

첫 실제 에셋이 생길 때만 다음 폴더를 만든다.

```text
game/Assets/_Project/Content/Art/Characters/
game/Assets/_Project/Content/Art/Houses/
game/Assets/_Project/Content/Art/Effects/
```

### 2. 용도별 적용

| 용도 | Unity 적용 방식 |
|---|---|
| HUD, 아이콘 | Canvas의 `Image` |
| 월드의 평면 캐릭터 | `SpriteRenderer` |
| 3D 몸체의 얼굴 | `SpriteRenderer` 또는 투명 `Quad` |
| 3D 모델 표면 전체 | UV가 있는 Mesh의 Material `Base Map` |

초기에는 별도 셰이더를 만들지 않고 URP 기본 `Unlit` 재질과 투명 PNG로 시작한다. 카메라 방향을 따라야 한다면 얼굴이나 평면 캐릭터만 카메라를 보도록 회전시킨다.

### 3. 교체 순서

1. PNG를 `Content/Art`에 추가한다.
2. 투명 영역이 필요하면 Import Settings에서 알파를 확인한다.
3. `SpriteRenderer` 또는 URP Material에 이미지를 연결한다.
4. 프리팹의 `VisualRoot` 아래에 배치한다.
5. Collider와 Root Transform은 바꾸지 않는다.
6. Play Mode와 Web 빌드에서 투명도, 크기, 정렬을 확인한다.

표정 애니메이션은 필요해질 때 `SpriteRenderer.sprite` 교체부터 시작한다. 실제로 파츠 애니메이션이 필요하다는 증거가 생기기 전에는 Spine을 추가하지 않는다.

## AI 이미지 제작 기준

AI는 권리를 초기화하는 도구가 아니다. 다음 세 범위를 각각 확인해야 한다.

1. 원작 이미지를 생성 서비스에 입력할 권리
2. 결과물이 트릭컬 2차 창작 가이드에 맞는지
3. 생성 서비스 출력물을 게임과 포트폴리오에 사용할 수 있는지

### 권장 흐름

```text
원작은 열람만 함
→ 직접 러프·실루엣·캐릭터 시트 제작
→ 자체 제작 시트를 AI 레퍼런스로 입력
→ 각도·표정·의상 변형 생성
→ 사람이 윤곽·색상·파츠를 정리
→ Unity용 PNG 또는 텍스처로 내보내기
```

원작에서 추출한 PNG를 그대로 외부 AI 서비스에 올리거나, 원본을 약간만 바꾼 결과물을 최종 에셋으로 사용하지 않는다. 원본 이미지를 AI 레퍼런스로 꼭 사용하려면 에피드게임즈에 **AI 서비스 업로드, 공개 저장소, 무료 Web·Windows 배포와 포트폴리오 사용 범위**를 적어 서면으로 문의한다.

### 도구 선택

| 작업 | 우선 후보 | 이유 |
|---|---|---|
| 다중 표정·각도 시트 초안 | Seedream 5.0 계열 | 다중 레퍼런스와 관련 이미지 생성 |
| 선택본 반복 수정 | GPT Image 최신 모델 | 대화형 편집과 부분 수정 |
| 배경 제거·레이어·색상 마감 | Photoshop·Firefly | 사람이 최종 결과를 통제 |
| 미술 방향 탐색 | Midjourney | 콘셉트 탐색용, 최종 고정에는 후순위 |

로컬 Creative Studio는 Seedream용 UI와 저장 파이프라인이지만 생성 요청은 BytePlus ModelArk 클라우드로 전송된다. 로컬 도구라는 이유로 원본 이미지가 기기 밖으로 나가지 않는 것은 아니다.

## AI 음원·효과음 제작 기준

전체 OST는 M4 이후에 만든다. M1·M2에서는 다음 정도면 충분하다.

- 비행 환경음 루프 1개
- 선몽·악몽 발사음 각 1개
- 플레이어·집 피격음 각 1개
- 집 수면·기상음
- 개꿈 상태용 짧은 왜곡 루프
- 검증 영상용 BGM 1개

### 서비스 선택

| 작업 | 우선 후보 | 주의사항 |
|---|---|---|
| BGM | Suno 유료 플랜 | 유료 구독 중 생성한 적용본만 사용 |
| SFX·환경음 | ElevenLabs 유료 플랜 | 게임에 통합하여 사용하고 원본 SFX 재판매 금지 |
| BGM과 SFX를 한 서비스로 통일 | ElevenLabs Music + Sound Effects | 배포 규모와 게임 라이선스 조건 재확인 |
| 인스트루멘털·로컬 후처리 중심 | Stable Audio | 루프와 스템은 DAW 후처리 전제 |
| Adobe 구독 중 보조 SFX | Firefly Sound Effects | 음악보다 효과음과 환경음에 적합 |

무료 플랜에서 만든 결과를 나중에 결제하여 소급 사용한다고 가정하지 않는다. 실제 적용본을 생성한 날짜의 플랜, 약관과 영수증을 보관한다.

### 원작 OST를 참조하지 않는 프롬프트

원작 음악 파일을 audio-to-audio 입력으로 올리거나 곡명·작곡가명을 직접 넣지 않는다. 음악적 속성만 기술한다.

```text
60-second seamless instrumental game loop,
whimsical toy orchestra, bouncy pizzicato strings,
celesta, bass clarinet and light hand percussion,
6/8 at 118 BPM, playful and slightly chaotic,
no vocals, no recognizable existing melody
```

## 저장소와 출처 기록

첫 오디오가 생길 때만 다음 폴더를 만든다.

```text
game/Assets/_Project/Content/Audio/Music/
game/Assets/_Project/Content/Audio/SFX/
```

- 편집용 WAV, PSD, FBX 등은 `.gitattributes`의 Git LFS 규칙을 사용한다.
- 작은 PNG와 텍스트는 일반 Git으로 관리한다.
- 원작에서 추출한 참고 이미지를 저장소나 LFS에 올리지 않는다.
- 첫 외부·AI 에셋을 적용할 때 `CREDITS.md` 또는 `THIRD_PARTY_NOTICES.md`를 만든다.

에셋별로 다음을 기록한다.

```text
파일명:
용도:
제작자 또는 서비스:
모델·버전:
생성일:
생성 당시 플랜:
프롬프트:
사람이 수정한 내용:
라이선스 근거 URL:
```

## 단계별 적용 시점

| 단계 | 이미지·음원 범위 |
|---|---|
| M0 | 회색 프리미티브, 무음 가능 |
| M1 | 기능 판독용 색상, 임시 발사·피격음 |
| M2 | 로컬·원격 플레이어와 팀 구분이 되는 최소 표현 |
| M3~M4 | 게임 상태가 읽히는 표정·집·투사체와 기본 BGM |
| M5 | 로그·Raw 상태와 화면 표현 일치 검증 |
| M6 | 최종 아트, VFX, 사운드, 크레딧과 공개 고지 |

## 공개 전 체크

- [ ] 에피드게임즈 최신 2차 창작 가이드를 다시 확인했다.
- [ ] 원작 로고와 추출 리소스가 저장소·빌드에 없다.
- [ ] 외부 에셋의 사용 범위와 출처가 기록돼 있다.
- [ ] AI 서비스의 생성 당시 플랜과 게임 사용 권리를 기록했다.
- [ ] Web·Windows 빌드에서 이미지와 음원이 정상 재생된다.
- [ ] README, NOTICE와 CREDITS의 설명이 서로 일치한다.

## 2026-07-13 기준 공식 참고자료

- [트릭컬 리바이브 2차 창작 가이드라인](https://epidgames.oqupie.com/portal/2399/article/73315)
- [BytePlus ModelArk 이미지 생성 API](https://docs.byteplus.com/en/docs/ModelArk/1541523)
- [OpenAI 이미지 생성 가이드](https://developers.openai.com/api/docs/guides/image-generation)
- [OpenAI 이용약관](https://openai.com/policies/terms-of-use/)
- [Adobe Firefly 레퍼런스 이미지 가이드](https://helpx.adobe.com/ca/firefly/how-to/generate-image-using-reference-image.html)
- [Suno 유료 생성물 권리 안내](https://help.suno.com/en/articles/9601665)
- [Eleven Music](https://elevenlabs.io/docs/overview/capabilities/music)
- [ElevenLabs Sound Effects](https://elevenlabs.io/docs/overview/capabilities/sound-effects)
- [Stable Audio 라이선스](https://stability.ai/license)
- [Adobe Firefly Sound Effects](https://helpx.adobe.com/firefly/web/work-with-audio-and-video/work-with-audio/text-to-sound-effects.html)
