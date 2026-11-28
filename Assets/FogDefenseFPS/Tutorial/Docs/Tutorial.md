# FogDefenseFPS 실습 순서

Unity URP 프로젝트에서 건물, 바닥, 조명, 카메라 스택, Canvas와 TMP HUD가 준비된 씬으로 시작합니다. GameManager, Fog Defense Session, Combat Feedback은 Transform만 있는 빈 오브젝트입니다.

1. **Tools → Fog Defense FPS → Set Up and Open GameManager**를 한 번 실행해 씬을 등록합니다.
2. **Open Workshop Starter**로 WorkshopManager와 WorkshopArena를 함께 엽니다. v1부터 v4까지 같은 씬에 스크립트와 설정을 추가합니다. 원본을 보존하려면 두 씬을 복제하고, v1에서 복제한 아레나의 이름과 Build Profiles Scene List를 사용합니다.
3. 각 단계는 WorkshopManager의 **Stage**를 바꿔 같은 시작 씬에서 실습합니다. 완성본은 **Set Up and Open GameManager**에서 비교합니다.

- [v1 안개 모드, 밀도, Halo와 Bloom 비교](v1-Fog.md)
- [v2 반복 맵과 실제 건물 배치](v2-Track.md)
- [v3 무기, Crosshair, 명중 파티클과 몬스터 밸런스](v3-FPS-SO.md)
- [v4 피격 Volume과 추가 후처리 비교](v4-Damage-Volume.md)

**Export Unity Package**는 Runtime, Editor, Scenes, Data, Prefabs, Materials, Textures, Tutorial/Docs를 폴더별로 내보냅니다. 가져올 프로젝트에는 URP, Input System, Unity UI와 TextMeshPro Essential Resources가 필요합니다. 가져온 후 설정 메뉴로 해당 프로젝트의 씬 목록을 등록합니다.

## 검증 기록

Unity 6000.0.57f1 배치 Play Mode에서 시작 씬의 카메라 스택, HUD, 48m 바닥과 빈 컴포넌트용 오브젝트를 확인했습니다. 지침대로 컴포넌트를 연결한 뒤 12초 분량의 전진을 적용하면 두 설정 모두 54m 전진했고, Repeat Track을 켠 경우에만 청크가 생성되었습니다. 이전 단계별 배치 테스트에서는 프리로드, 안개 거리 변화, 청크 재배치, 사격 시 탄약 감소, 피격 시 Volume Weight, 실습용 SO 연결을 확인했습니다. 색과 가시성의 차이는 각 문서의 Game 뷰 절차로 비교합니다.



