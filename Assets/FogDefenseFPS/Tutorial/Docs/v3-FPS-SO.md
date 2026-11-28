# v3 총기 연결과 사양 실험

World Camera에는 Weapon Camera가 오버레이로 연결되어 있고 Canvas와 HUD가 준비되어 있습니다.

1. Data/Practice Pistol을 복제해 **Workshop Pistol**을 만듭니다. **View Model**에 Prefabs/Pistol Model을 연결합니다. Workshop Session의 **Weapons → Element 0**에 이 권총을 연결하고 Rifle과 Bazooka는 유지합니다.
2. WorkshopManager의 **Stage**를 ScriptableObjects로 바꾸고 Practice Data에 Workshop Session을 유지합니다.
3. Play 후 좌클릭으로 권총을 쏩니다. 조준점이 표적에 맞으면 명중 표시와 스파크를 확인합니다. 2로 라이플을 선택해 연사하고, 3으로 바주카를 선택해 한 발 쏜 뒤 R로 재장전합니다.

| 설정 | 비교할 결과 |
| --- | --- |
| Magazine 9 → 3 | 다시 Play할 때 세 발로 시작합니다. |
| Damage 38 → 17 | HP가 34인 Scout가 한 발 대신 두 발에 파괴됩니다. |
| Reload Seconds 0.95 → 2 | R을 누른 뒤 재장전 HUD의 대기 시간이 길어집니다. |
| Automatic 켜기, Shot Interval 0.24 → 0.12 | 좌클릭을 누른 상태의 발사 간격이 짧아집니다. |
| Equip Seconds / Spread / Blast Radius | 각각 교체 뒤 발사 대기, 조준점 주변 탄 분산, 착탄점 주변 범위 피해를 바꿉니다. 하나씩 바꾸며 비교합니다. |

Magazine은 Play 시작 때 탄창에 반영됩니다. 표적도 실험하려면 Scout SO를 복제해 Health나 Prefab을 바꾸고 **Workshop Session → Waves → Element 0 → Threats → Element 0**에 연결합니다.

## Crosshair와 명중 표시 만들기

1. WorkshopArena의 **HUD → Reticle and Session Message**에서 Rect Transform 앵커와 피벗을 화면 중앙으로 맞춥니다. TMP Alignment는 가운데, Font Size는 **20 / 28 / 36**으로 비교하고 기본 색은 배경과 구분되도록 선택합니다.
2. **Fog Defense Session → Fog Defense Game → Crosshair**에서 **Crosshair Glyph**를 + 또는 •, **Hit Glyph**를 x, **Hit Color**를 주황색으로 설정합니다. TMP 폰트가 표시할 수 있는 문자를 사용합니다.
3. 빗나간 탄과 명중한 탄을 비교합니다. 빗나가면 기본 조준점이 남고 명중하면 잠깐 Hit Glyph와 Hit Color가 표시됩니다. 해상도를 바꿔도 화면 중앙인지 확인합니다.

## 히트 파티클 구현하고 조정하기

1. 준비된 빈 **Combat Feedback**에 **Combat Feedback** 컴포넌트를 붙입니다. **Fog Defense Session → Fog Defense Game → Feedback**에 연결합니다. **Damage Volume** 슬롯은 v4에서 연결합니다.
2. **Hit Particles**에서 Spark Count를 12, Blast Spark Count를 30으로 두고 권총과 바주카를 각각 맞혀 비교합니다. Spark Mesh나 Spark Material을 비우면 Outpost Environment의 Marker에서 가져옵니다. 머티리얼을 바꿔 보려면 **Materials/Amber**나 **Materials/Jade**를 Spark Material에 연결하고 다시 Play합니다.
3. Spark Count를 **0 → 12 → 24**, Spark Speed를 **3 → 6 → 10**, Spark Size Scale을 **0.5 → 1 → 1.5**로 각각 바꿉니다. 명중 지점에서 퍼지는 개수, 속도, 크기를 비교합니다. 0으로 설정해도 조준점의 명중 표시는 확인할 수 있습니다.
4. [CombatFeedback.Hit](../../Runtime/CombatFeedback.cs)에서 ParticleSystem이 충돌 위치에 파티클을 방출하는 부분을 확인합니다. [FogDefenseGame.Fire](../../Runtime/FogDefenseGame.cs)에서 일반 사격은 명중 위치, 바주카는 착탄 위치를 전달합니다.

## 몬스터 체력 밸런스와 투사체 추가

1. **Data/Scout**를 복제해 **Workshop Scout**를 만들고 Workshop Session의 **Waves → Element 0 → Threats → Element 0**에 넣습니다. 권총 피해를 17로 고정하고 Scout 체력을 **17 / 34 / 51**로 바꿔 각각 명중 1 / 2 / 3회에 파괴되는지 비교합니다. 스폰된 표적은 생성 시 체력을 읽으므로 변경한 값은 새 표적에서 확인합니다.
2. 빈 루트 아래 Cube, Sphere, Capsule 등을 조합하거나 가져온 모델을 자식으로 넣습니다. 루트 피벗을 모델 중앙에 맞추고 Project 창으로 드래그해 **새 투사체 프리팹**을 만듭니다.
3. **Create → Fog Defense → Threat**를 선택해 SO를 만들고 **Prefab**에 새 프리팹을 연결합니다. **Health 68, Speed 5.6, Hit Radius 1.0, Impact Damage 15**부터 시작합니다. 모델 크기에 비해 명중 판정이 너무 넓거나 좁으면 Hit Radius를 조정합니다.
4. Workshop Session의 **Waves → Element 0 → Threats** 배열 크기를 2 이상으로 늘리고 다른 슬롯에 새 SO를 넣습니다. **ScriptableObjects** 실습은 이 배열을 순서대로 반복하므로 두 표적이 번갈아 나타납니다. **Complete**에서도 새 투사체를 쓰려면 해당 웨이브의 Threats에 넣습니다.
5. 빠르고 약한 표적과 느리고 튼튼한 표적을 번갈아 쏴 봅니다. 무기별 처치에 필요한 탄 수와 표적이 도달하기 전에 대응할 수 있는 시간을 기록합니다.


