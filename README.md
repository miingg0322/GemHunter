# GemHunter
### 'Do it! 유니티 6로 게임 제작&출시하기' 교재의 게임을 개선하는 프로젝트

문제 인식

교재의 코드에서 오브젝트 풀링을 구현하였지만 적 생성 이펙트와 재화(Gem) 획득 이펙트에만 사용하고 있었다. 스킬 투사체와 이펙트, 대미지 텍스트, 적 개체 등 반복적으로 등장하고 재사용 가능한 오브젝트가 많지만 풀링을 적용하지 않고 Instantiate, Destroy를 반복적으로 사용하고 있었다. 게임 규모가 작아 화면에 표시되는 오브젝트도 많지 않지만 모바일 게임이기 때문에 적은 양의 부하도 반복되다 보면 성능저하를 일으킬 수 있다고 생각했다. 그래서 앞서 언급한 재사용 가능한 오브젝트들에 대해 풀링을 적용하고 성능 차이를 비교하는 것을 목표로 삼았다. 이를 위해서 적 생성과 스킬 레벨 변경을 자유롭게 할 수 있는 테스트씬을 구성하였다. 우선 적 생성부터 Instantiate와 풀링을 사용한 생성으로 나누어 반복적인 생성에서 풀링의 효과를 측정할 수 있도록 구현하였다.

모든 테스트는 에디터에서 진행하였다.

<details>
<summary>적 생성 후 발견한 문제점</summary>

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
실험 조건

적 400마리, 모든 스킬 25레벨


- ####  수정하기 전의 프로파일러
<img width="765" height="472" alt="프로파일러_01_Instantiate" src="https://github.com/user-attachments/assets/f49be29d-624e-4290-bd2f-60eee352ea57" />

<img width="679" height="548" alt="게임플레이_01_Stats" src="https://github.com/user-attachments/assets/c099a984-70e8-46d4-876d-d1fa4a379bf0" />

반복적인 Instantiate와 Destroy가 많은 메모리를 사용하여 성능 저하를 일으키고 있었다.


