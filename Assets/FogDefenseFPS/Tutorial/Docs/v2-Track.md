# v2 전진을 확인하고 반복 맵 켜기

같은 시작 씬에 48m 길이의 바닥과 건물이 준비되어 있습니다. v1에서 연결한 GameManager와 런타임을 그대로 사용합니다.

1. WorkshopManager에서 **Stage**를 Track으로 바꾸고, Practice Data는 Workshop Session을 유지합니다.
2. Workshop Session의 **Forward Speed**를 4.5로 두고 **Repeat Track**을 끕니다. Play를 누르고 가까운 건물이 먼 건물보다 빠르게 지나가는지 봅니다. HUD에 Finite map과 Repetition off가 표시됩니다.
3. 약 11초 뒤 HUD의 Z가 48m를 지나면 바닥과 구조물이 끝나는 것을 확인합니다.
4. Play를 멈추고 **Repeat Track**을 켭니다. Fog Defense Game의 **Scenery**가 Outpost Environment에 연결됐는지 확인한 뒤 다시 Play합니다.
5. 같은 지점을 지나도 바닥과 건물이 이어지는지 봅니다. HUD의 **Chunks**는 일정하고 **Recycled**는 증가합니다.
6. Forward Speed를 9로 올려 도달 시간과 재배치 빈도를 비교합니다.

[OutpostTrack.cs](../../Runtime/OutpostTrack.cs)에서 48m 단위로 청크를 준비하고 뒤쪽 시야를 벗어난 청크를 전방으로 보내는 조건을 확인합니다. Repeat Track은 Play 시작 시 읽습니다.

## 실습 과제 · 블록아웃에 실제 건물 배치하기

1. Project 창에서 가져온 건물 프리팹을 WorkshopArena의 **Outpost Environment** 아래에 배치합니다. 블록아웃 큐브를 기준으로 건물의 위치, 높이, 회전을 맞춘 다음 해당 큐브를 비활성화합니다.
2. 건물과 장식의 Z 범위를 기본 청크의 **0~48m** 안에 맞춥니다. 이음새에 걸치는 건물이나 전진 경로를 막는 배치는 Game 뷰에서 위치를 조정합니다. **Basin**은 청크의 바닥이므로 유지합니다.
3. Repeat Track을 끄고 원래 한 청크를 확인한 뒤 켭니다. 같은 건물이 뒤로 지나간 뒤 전방 청크에서 다시 보이는지, 경계에 틈이나 겹침이 없는지 확인합니다. 가까운 건물과 멀리 배치한 건물의 패럴렉스도 비교합니다.

