using Xunit;

namespace Game.Core.Tests;

public class HouseTests
{
    // 원하는 state의 house를 뽑아주는 헬퍼
    private static House HouseIn(HouseState state)
    {
        House house = new House();

        switch (state)
        {
            case HouseState.FallingAsleep:
                house.OnSelected();
                return house;

            case HouseState.Sleeping:
                house.OnSelected();
                house.OnTick(House.FallAsleepDuration);
                return house;

            case HouseState.WakingUp:
                house.OnSelected();
                house.OnTick(House.FallAsleepDuration);
                house.OnTick(House.SleepingDuration);
                return house;

            // state = Awake
            default:
                return house;
        }
    }

    // OnSelected 메서드 모든 state 동작 테스트
    [Theory]
    [InlineData(HouseState.Awake, HouseState.FallingAsleep)]
    [InlineData(HouseState.FallingAsleep, HouseState.FallingAsleep)]
    [InlineData(HouseState.Sleeping, HouseState.Sleeping)]
    [InlineData(HouseState.WakingUp, HouseState.WakingUp)]
    public void OnSelected_GivenInitialState_TransitionsAsExpected(HouseState initial, HouseState expected)
    {
        // Arrange — initial 상태의 집 준비
        House house = HouseIn(initial);

        // Act — 활성 지목 사건을 넣음
        house.OnSelected();

        // Assert — 상태가 expected에 맞는지 확인
        Assert.Equal(expected, house.State);
    }

    // Awake일 때 OnTick 테스트
    [Fact]
    public void OnTick_Ignore_Awake()
    {
        // Arrange — 집을 Awake 상태로 준비
        House house = HouseIn(HouseState.Awake);

        // Act — OnTick 사건 주입
        house.OnTick(1f);

        // Assert — 상태가 Awake 그대로인지 확인
        Assert.Equal(HouseState.Awake, house.State);
    }

    // OnTick 메서드 임계값 충족(AboveThreshold) 동작 테스트
    [Theory]
    [InlineData(HouseState.FallingAsleep, House.FallAsleepDuration, HouseState.Sleeping)]
    [InlineData(HouseState.Sleeping, House.SleepingDuration, HouseState.WakingUp)]
    [InlineData(HouseState.WakingUp, House.WakingUpDuration, HouseState.Awake)]
    public void OnTick_AboveThreshold_TransitionsAsExpected(HouseState initial, float threshold, HouseState expected)
    {
        // Arrange — initial 상태의 집 준비
        House house = HouseIn(initial);

        // Act — 각 initial의 dt 임계값 충족
        house.OnTick(threshold);

        // Assert — 상태가 expected가 맞는지 확인
        Assert.Equal(expected, house.State);
    }

    // OnTick 메서드 임계값 미달(BelowThreshold) 동작 테스트
    [Theory]
    [InlineData(HouseState.FallingAsleep, House.FallAsleepDuration/2, HouseState.FallingAsleep)]
    [InlineData(HouseState.Sleeping, House.SleepingDuration/2, HouseState.Sleeping)]
    [InlineData(HouseState.WakingUp, House.WakingUpDuration/2, HouseState.WakingUp)]
    public void OnTick_BelowThreshold_TransitionsAsExpected(HouseState initial, float threshold, HouseState expected)
    {
        // Arrange — initial 상태의 집 준비
        House house = HouseIn(initial);

        // Act — 각 initial의 dt 임계값 미달
        house.OnTick(threshold);

        // Assert — 상태가 expected가 맞는지 확인
        Assert.Equal(expected, house.State);
    }

    // house의 state가 순환한 객체의 무결성 테스트
    [Fact]
    public void OnTick_Initialization_NoPrematureTransition()
    {
        // Arrange — WakingUp으로 생성한 집을 OnTick으로 Awake 변환
        House house = HouseIn(HouseState.WakingUp);
        // 일부로 임계치보다 높은 dt값 부여
        house.OnTick(House.WakingUpDuration+10);

        // Act — OnSelected -> OnTick(0)으로 상태 변환
        house.OnSelected();
        house.OnTick(0);

        // Assert — 상태가 FallingAsleep에서 변하는지 확인
        Assert.Equal(HouseState.FallingAsleep, house.State);
    }
}
