# v1 안개를 추가하고 거리 조절하기

## Unity의 환경 안개 켜기

1. 준비된 WorkshopArena를 Hierarchy에서 우클릭해 **Set Active Scene**을 선택합니다.
2. **Window → Rendering → Lighting → Environment**에서 Fog를 켜고 Mode를 Linear로 설정합니다. 카메라 배경과 비슷한 청회색으로 맞춥니다.
3. Game 뷰에서 **Start 10 / End 45**와 **Start 3 / End 15**를 비교합니다. Start는 안개가 섞이기 시작하는 거리이고 End는 완전히 안개 색으로 보이는 거리입니다. End를 유지하고 Start만 올리면 앞쪽이 선명한 구간이 길어집니다. 씬을 저장합니다.

## 런타임 연결

1. WorkshopArena의 빈 **Fog Defense Session**에 **Fog Defense Game**을 추가합니다. **Data**에 Outpost Session, **World Camera**에 준비된 카메라, **Status**와 **Center**에 HUD의 Status와 Reticle and Session Message를 연결합니다. **Scenery**에는 Outpost Environment를 연결합니다. Feedback은 v4에서 연결합니다.
2. Data/Fog Practice를 복제해 **Workshop Session**을 만듭니다. WorkshopManager의 빈 **GameManager**에 **Game Manager**를 추가하고 Arena Scene Name을 WorkshopArena, Stage를 Fog, Practice Data를 Workshop Session으로 설정합니다. 두 씬을 저장하고 Play합니다.
3. Play 중에는 [UpdateFog](../../Runtime/FogDefenseGame.cs)가 Lighting 안개 값과 카메라 컬링을 갱신합니다. Game 뷰에 초점이 없으면 클릭하여 실습을 시작합니다.

| 바꿀 값 | 관찰할 결과 |
| --- | --- |
| Final Visibility 14 → 25 | 최종 Cull이 25m로 늘어 더 먼 물체까지 렌더링됩니다. |
| Fog Start Ratio 0.22 → 0.45 | 안개가 시작되기 전의 선명한 구간이 길어집니다. |
| Fog End Ratio 0.86 → 0.65 | 더 가까운 거리에서 완전히 안개 색이 됩니다. |
| Fog Seconds 100 → 40 | Fog 단계는 4배속이라 최종 거리에 도달하는 시간이 25초에서 10초로 줄어듭니다. |

Workshop Session에서 한 번에 한 값씩 바꾸고, HUD의 Near / Far / Cull 및 건물 윤곽을 비교합니다. Fog Color도 바꿔 보면서 카메라 배경색이 함께 바뀌는지 확인합니다.

## 안개 모드와 밀도 비교

1. Play를 멈추고 Lighting의 Environment에서 Fog Mode를 **Linear → Exponential → Exponential Squared**로 바꿉니다. Linear는 Start와 End를 사용하며, 두 지수 모드는 Density를 사용합니다.
2. 두 지수 모드에 모두 Density **0.025**를 넣고 같은 카메라 위치에서 가까운 기둥과 먼 기둥의 윤곽을 비교합니다. 같은 모드에서 Density를 **0.01 → 0.025 → 0.06** 순으로 바꿔 거리별로 얼마나 빨리 가려지는지 봅니다.
3. Play 중에도 실험하려면 **Workshop Session**의 **Fog Mode / Fog Density**를 바꿉니다. 비교 도중 시간이 변수로 들어오지 않게 Initial Visibility와 Final Visibility를 둘 다 **55**로 둡니다. 실험 후 Final Visibility를 14로 되돌리면 진행에 따라 안개 밀도가 높아지고 Cull이 줄어듭니다.
4. HUD에서 **Density** 또는 **Near / Far**와 **Cull**을 함께 읽습니다. Density를 높였을 때 가까운 건물도 흐려지는 현상과 Cull만 낮췄을 때 먼 건물이 렌더링에서 제외되는 현상을 비교합니다.

빌드에서도 런타임에 세 모드를 전환하려면 **Project Settings → Graphics → Shader Stripping → Fog Modes**를 Custom으로 설정하고 세 모드를 모두 유지합니다. [Unity Graphics Settings](https://docs.unity3d.com/6000.0/Documentation/Manual/class-GraphicsSettings.html)

## Halo Texture와 URP 광륜 실험

Lighting의 **Halo Texture / Halo Strength**는 Built-in Render Pipeline의 Halo 설정입니다. URP 실습의 광륜은 **Lens Flare (SRP)**로 만들고 **Flare Texture**로 모양을 비교합니다. [Unity 렌더 파이프라인별 Halo 지원](https://docs.unity3d.com/2021.3/Documentation/Manual/visual-effects-lens-flares.html), [URP Lens Flare 데이터](https://docs.unity3d.com/kr/6000.0/Manual/urp/shared/lens-flare/lens-flare-asset.html)

1. **Set Up and Open GameManager**를 실행해 실습 텍스처와 데이터 에셋을 준비한 뒤 **Open Workshop Starter**로 돌아옵니다.
2. WorkshopArena에서 가까운 기둥 옆에 빈 오브젝트 **Halo Test**를 놓습니다. 카메라 정면을 기준으로 위치 **(2, 2, 10)**에서 시작합니다.
3. **Lens Flare (SRP)**를 붙이고 **Lens Flare Data**에 **Data/Soft Halo Flare**를 연결합니다. **Intensity**와 **Scale**을 1로 두고 Game 뷰에서 확인합니다. 카메라의 Post Processing이 활성화되어 있는지도 확인합니다.
4. 같은 컴포넌트에서 **Ring Halo Flare**로 바꿉니다. 부드러운 원형과 중심이 비어 있는 링을 비교합니다. 데이터 에셋의 Image 요소에서 **Flare Texture**만 **Textures/Soft Halo**와 **Textures/Ring Halo** 사이에서 바꿔도 모양을 비교할 수 있습니다. 기본 에셋을 보존하려면 먼저 복제합니다.
5. Intensity를 **0.3 → 1 → 2**, Scale을 **0.5 → 1 → 1.5**로 하나씩 바꿔 밝기와 크기를 비교합니다. **Occlusion**을 켜고 기둥 뒤로 옮겨 가림을 확인합니다. 안개 밀도를 바꿀 때는 건물의 흐려짐과 광륜의 화면 효과를 따로 관찰합니다. [URP Lens Flare 컴포넌트](https://docs.unity3d.com/kr/6000.0/Manual/urp/shared/lens-flare/lens-flare-srp-reference.html)

### Bloom으로 밝은 물체의 번짐 비교

1. 별도 Global Volume을 만들고 프로필에 **Bloom**을 추가합니다. 카메라의 Post Processing과 HDR이 활성화되어 있는지 확인합니다.
2. 가까운 Marker의 머티리얼을 복제하고 **Emission**을 켜서 HDR 색을 밝게 설정합니다.
3. Bloom의 **Intensity**를 0과 0.7, **Scatter**를 0.3과 0.8로 비교합니다. **Threshold**를 올려 더 밝은 픽셀부터 번짐이 남는지 확인합니다. [URP Bloom 설정](https://docs.unity3d.com/kr/6000.0/Manual/urp/post-processing-bloom.html)

