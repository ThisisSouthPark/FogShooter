# v4 피격 Volume 수치 조정

## 준비된 빈 오브젝트에 효과 연결

1. WorkshopArena의 빈 **Combat Feedback**에 **Volume**을 추가합니다. Mode는 Global, Priority는 10, Weight는 0으로 설정합니다. **Profile → New**로 실습용 프로필을 만듭니다.
2. **Color Adjustments → Color Filter**를 체크해 #FF9E9E를 설정합니다. **Vignette**의 Color, Intensity, Smoothness를 체크하고 #D90406, 0.68, 0.55를 입력합니다.
3. v3에서 추가한 **Combat Feedback** 스크립트를 사용합니다. v3를 건너뛰었다면 같은 오브젝트에 추가합니다. **Damage Volume** 슬롯에 Volume을 연결하고, **Fog Defense Session → Fog Defense Game → Feedback**에는 이 컴포넌트를 연결합니다. 준비된 World Camera의 Post Processing이 켜져 있는지 확인합니다.
4. WorkshopManager의 **Stage**를 DamageVolume으로 바꾸고 Play를 누릅니다. H를 누르면 HP가 1 줄고 HUD의 Volume Weight가 1에서 0으로 내려갑니다.

## 같은 상황에서 값 비교

1. 같은 곳을 바라본 채 Vignette **Intensity**를 0.20 / 0.68 / 0.85로 하나씩 바꿔 매번 H를 누릅니다. 피격이 구분되면서 조준을 유지할 수 있는 강도를 고릅니다.
2. Intensity를 고정하고 **Smoothness**를 0.20 / 0.80으로 비교합니다. 화면 가장자리와 중앙 사이의 경계를 봅니다.
3. Color Filter를 흰색과 붉은색으로 비교합니다. 흰색일 때는 화면 전체의 붉은 색조가 빠지고 Vignette가 남습니다.
4. 원하는 프로필 값으로 씬을 저장합니다. [CombatFeedback.cs](../../Runtime/CombatFeedback.cs)는 Weight의 변화를 담당하고, 색과 강도는 연결한 프로필에서 가져옵니다.

Play를 멈추고 **Stage**를 Complete로 바꿉니다. 설정한 안개, 반복 맵, 무기, 피격 Volume을 한 번에 확인합니다. 접근한 표적과 부딪히면 H 실습과 같은 효과가 발생합니다. 웨이브가 끝나면 1~3으로 강화를 선택합니다. 완성본은 **Set Up and Open GameManager**에서 실행합니다.

## 다른 URP Volume 효과 비교

피격 시에만 보이게 하려면 v4에서 만든 **피격 프로필**에 Override를 추가합니다. 환경에 계속 적용되는 효과를 보려면 **별도의 Global Volume**과 프로필을 만든 뒤 Weight 1에서 비교합니다. 피격 Volume은 Priority 10, 환경 실험 Volume은 5로 두면 같은 항목을 덮어쓸 때 피격 효과가 우선합니다. 각 값의 체크박스를 켠 뒤 한 번에 하나씩 조정합니다. [Unity URP Volume 효과 목록](https://docs.unity3d.com/kr/6000.0/Manual/urp/EffectList.html)

| Add Override → Post-processing | 실습 |
| --- | --- |
| Chromatic Aberration | 피격 프로필에 추가하고 Intensity **0 / 0.2 / 0.5**에서 H를 누릅니다. 화면 모서리 윤곽의 색 분리가 붉은 색조 위에 얼마나 보이는지 비교합니다. |
| Film Grain | 피격 프로필에 추가합니다. Type을 고정한 뒤 Intensity **0.1 / 0.4**를 비교합니다. Response를 올려 밝은 부분의 입자가 줄어드는지 확인합니다. |
| Color Adjustments | 환경 프로필에서 Saturation **0 / -35 / -70**과 Contrast **0 / 20**을 비교합니다. 각각 체크한 필드만 적용되므로 환경의 채도와 피격 Color Filter가 함께 보이는지 확인합니다. |
| Bloom | 가까운 Marker의 발광 머티리얼을 준비하고 환경 프로필에서 Threshold **0.9 / 1.5**, Intensity **0 / 0.7**, Scatter **0.3 / 0.8**을 하나씩 비교합니다. 밝은 표식의 번짐을 관찰합니다. |
| Depth of Field | 환경 프로필에서 **Gaussian** 모드를 선택합니다. Start / End를 **8 / 20m**와 **20 / 40m**로 비교해 먼 건물이 흐려지기 시작하는 거리를 확인합니다. |

마지막으로 피격 프로필에 Vignette와 Chromatic Aberration을 함께 켜고 **H**를 누릅니다. Volume Weight가 줄어들 때 두 효과가 함께 사라지는지 확인하고, 조준점과 표적 윤곽을 읽을 수 있는 강도를 선택합니다.


