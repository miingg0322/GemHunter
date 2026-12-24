# GemHunter
### 'Do it! 유니티 6로 게임 제작&출시하기' 교재의 게임을 개선하는 프로젝트

문제 인식

교재의 코드에서 오브젝트 풀링을 구현하였지만 적 생성 이펙트와 재화(Gem) 획득 이펙트에만 사용하고 있었다. 스킬 투사체와 이펙트, 대미지 텍스트, 적 개체 등 반복적으로 등장하고 재사용 가능한 오브젝트가 많지만 풀링을 적용하지 않고 Instantiate, Destroy를 반복적으로 사용하고 있었다. 게임 규모가 작아 화면에 표시되는 오브젝트도 많지 않지만 모바일 게임이기 때문에 적은 양의 부하도 반복되다 보면 성능저하를 일으킬 수 있다고 생각했다. 그래서 앞서 언급한 재사용 가능한 오브젝트들에 대해 풀링을 적용하고 성능 차이를 비교하는 것을 목표로 삼았다. 이를 위해서 적 생성과 스킬 레벨 변경을 자유롭게 할 수 있는 테스트씬을 구성하였다. 우선 적 생성부터 Instantiate와 풀링을 사용한 생성으로 나누어 반복적인 생성에서 풀링의 효과를 측정할 수 있도록 구현하였다.

모든 테스트는 에디터에서 진행하였다.

<details>
<summary>가장 높은 스파이크와 주기적 스파이크</summary>

<img width="1540" height="795" alt="프로파일러 Instantiate 스파이크" src="https://github.com/user-attachments/assets/5ae26812-33a2-4197-8d4f-ff1e69d0a288" />

적 400마리를 생성하고 프로파일러를 확인한 결과 (Instantiate Calls 400 , GC Alloc 10.5 MB)

가장 높게 치솟은 스파이크는 확인 결과 EditorLoop였다.

<img width="1540" height="787" alt="프로파일러 에디터 스파이크" src="https://github.com/user-attachments/assets/7eebfe65-0b96-43d6-b002-f6cca273085e" />

한편 적 생성 이전부터 주기적인 스파이크가 발생하고 있었고 생성 후에도 이어졌다.
<img width="1519" height="863" alt="프로파일러 주기적 스파이크" src="https://github.com/user-attachments/assets/f140e25e-1aa8-4a3f-90ae-f84ff06bde73" />

PlayerBase에서 400B의 GC Alloc이 주기적으로 발생하고 있었고, 생성된 적의 수 만큼의 Update가 호출됐다. 400B가 큰 메모리는 아니기에 큰 문제는 아니지만 원인을 찾고자 PlayerBase의 Update를 살펴봤다.

```
    void Update()
    {
        if (Target == null)
            targetMark.gameObject.SetActive(false);

        SearchTarget();
        Recovery();
        UpdateEXP();
    }
```
SearchTarget, Recovery, UpdateEXP 각각 하나씩 실행하도록 나머지 두 개의 메소드는 주석처리해 프로파일러를 확인해본 결과 Recovery에서 300B가 넘는 메모리를 사용하고 있었다.
```
    private void Recovery()
    {
        if (Stats.CurrentHP.DefaultValue < Stats.GetStat(StatType.HP).Value)
            Stats.CurrentHP.DefaultValue += Time.deltaTime * Stats.GetStat(StatType.HPRecovery).Value;
        else
            Stats.CurrentHP.DefaultValue = Stats.GetStat(StatType.HP).Value;
    }

    // EntityStats의 GetStat
    public readonly Stat GetStat(Stat stat) =>
        stats.FirstOrDefault(s => s.StatType == stat.StatType);
    public readonly Stat GetStat(StatType statType) =>
        stats.FirstOrDefault(s => s.StatType == statType);
```
원인은 Stats.GetStat으로 추정된다. 
  
</details>

적 생성에 오브젝트 풀링 적용시 메모리 사용 변화량 측정



### 적 생성 최적화 (Object Pooling 적용)
**일반 생성(Instantiate) :** `Instantiate 400회` / `GC Alloc 10.5MB` / `Time ms 536.86`


<img width="1329" height="871" alt="비교 Instantiate 01" src="https://github.com/user-attachments/assets/bc5d5100-2941-4643-a5c6-0eb11c40b93c" />

&nbsp;

**풀링 적용 후(첫번째 재사용) :** `Activate, Deactivate 각 400회` / `GC Alloc 0B` / `Time ms 20.42(14.57 + 5.85)`


<img width="1319" height="867" alt="비교 Pooling 02" src="https://github.com/user-attachments/assets/a77dc419-0e0f-416e-b001-9db29d3e4048" />

&nbsp;

**풀링 구조 개선 후(첫번째 재사용) :** `Instantiate, Activate, Deactivate 호출 0회`


<img width="1120" height="867" alt="비교 Pooling 수정 후" src="https://github.com/user-attachments/assets/7d386598-d584-406e-b2bf-30fb112566c3" />

&nbsp;

**EventSystem.Update()** 를 기준으로 GC Alloc과 Time ms를 비교하면 아래와 같다.


- **일반 생성(Instantiate):** `10.5 MB` / `541.33 ms`

- **풀링 적용(첫번째 재사용):** `8.7 KB` / `22.81 ms`

- **개선한 풀링(첫번째 재사용):** `0.7 KB` / `0.09 ms`

첫 풀링 적용 후 데이터를 살펴보니 GC Alloc과 Time ms가 대폭 줄었다. 
다만 3번의 재사용 시행에서 GC Alloc이 0.7 ~ 16.7 KB 까지 변동한 점과 Activate/Deactivate의 GC Alloc이 0B로 동일한 걸 봤을 때
다른 요인으로 메모리가 할당된 것으로 보였다. 

또 Activate와 Deactivate가 각각 400회씩 호출된다는 점이 눈에 띄었다. 같은 수의 적을 생성하는데 활성화/비활성화가 불필요하기 때문에 이 부분을 수정하고자 하였다.
코드를 살펴보니 원인이 명확했다.

``` 
    기존 코드 InitEnemies() 일부

            if (poolToggle.isOn)
            {
                enemyPool.DeactivateAllPoolItems();
                enemies.Clear();
            }
```

기존 코드에서 풀링을 사용해 적을 생성(재사용)하는 경우 생성된 적들을 모두 비활성화했다. 불필요한 Activate/Deactivate 호출을 줄이기 위해 필요한 만큼만 활성화 또는 비활성화 하도록 적 생성 메소드와 초기화 메소드를 수정하였다. 

```
    private void InitEnemies(int count)
    {
            ...
            if (poolToggle.isOn)
            {
                // 초과분 만큼 비활성화
                if (count <= enemyPool.ActiveCount)
                {
                    int removeCount = enemyPool.ActiveCount - count;
                    for (int i = 0; i < removeCount; i++)
                    {
                        enemyPool.DeactivatePoolItem(enemies[0].gameObject);
                        enemies.RemoveAt(0);
                    }
                    return;
                }
            }
            ...
    }
```

InitEnemies의 경우 매개변수로 생성하고자 하는 적의 수를 받아 오브젝트풀에 활성화된 적의 수보다 적은만큼 비활성화하도록 수정하였다.

```
    private void SpawnEnemiesOnePoint(int count)
        {
            ...
            // 필요한 만큼만 활성화
            int addCount = count - enemyPool.ActiveCount;
            for (int i = 0; i < addCount; i++)
            {
                GameObject poolObject = enemyPool.ActivatePoolItem(spawnPoints[spawnIndex++], transform);
                enemies.Add(poolObject.GetComponent<EntityBase>());
                if (spawnIndex % spawnPoints.Count == 0)
                    spawnIndex = 0;
            }
            ...
        }
```
적 생성의 경우 생성하고자 하는 적의 수가 활성화된 적의 수보다 많은 만큼만 활성화 또는 생성하도록 수정하였다.


<details>
<summary>반복 측정 프로파일러 캡처 모음</summary>

- **일반 Instantiate 02:** `529.43 ms` / `GC Alloc 10.5 MB`
- **풀링 01 (초기 생성 포함):** `618.72 ms` / `GC Alloc 10.6 MB` (`Instantiate` 400, `Activate` 400, `Deactivate` 400)
- **풀링 02 (재사용 1):** `22.81 ms` / `GC Alloc 8.7 KB`
- **풀링 03 (재사용 2):** `20.94 ms` / `GC Alloc 16.7 KB`
- **풀링 04 (재사용 3):** `22.69 ms` / `GC Alloc 0.7 KB`

<img width="1317" height="869" alt="비교 Instantiate 02" src="https://github.com/user-attachments/assets/cd4509de-eb25-49d6-b541-fb1dcb95c5de" />
<img width="1319" height="870" alt="비교 Pooling 01" src="https://github.com/user-attachments/assets/5cd5e063-c2cf-4164-9f47-dd6f8aa886a4" />
<img width="1319" height="867" alt="비교 Pooling 02" src="https://github.com/user-attachments/assets/21eb7c01-89e8-4db4-b9f8-0cdedcabe60b" />
<img width="1317" height="868" alt="비교 Pooling 03" src="https://github.com/user-attachments/assets/e78a313f-8e47-4300-b6dd-5789a6950738" />
<img width="1321" height="867" alt="비교 Pooling 04" src="https://github.com/user-attachments/assets/bf4ec653-a0a2-4807-8b82-d77511f40507" />

</details>


실험 조건

적 400마리, 모든 스킬 25레벨


- ####  수정하기 전의 프로파일러
<img width="765" height="472" alt="프로파일러_01_Instantiate" src="https://github.com/user-attachments/assets/f49be29d-624e-4290-bd2f-60eee352ea57" />

<img width="679" height="548" alt="게임플레이_01_Stats" src="https://github.com/user-attachments/assets/c099a984-70e8-46d4-876d-d1fa4a379bf0" />

반복적인 Instantiate와 Destroy가 많은 메모리를 사용하여 성능 저하를 일으키고 있었다.


