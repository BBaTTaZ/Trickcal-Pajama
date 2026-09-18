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

    // FallingAsleep일 때 OnTick 테스트
    [Fact]
    public void OnTick_AboveThreshold_Sleeping()
    {
        // Arrange — 집을 FallingAsleep 상태로 준비
        House house = HouseIn(HouseState.FallingAsleep);

        // Act — 임계값만큼 dt 누적
        house.OnTick(House.FallAsleepDuration);

        // Assert — 상태가 Sleeping인지 확인
        Assert.Equal(HouseState.Sleeping, house.State);
    }

    [Fact]
    public void OnTick_BelowThreshold_FallingAsleep()
    {
        // Arrange — 집을 FallingAsleep 상태로 준비
        House house = HouseIn(HouseState.FallingAsleep);

        // Act — 임계값보다 적게 dt 누적
        house.OnTick(House.FallAsleepDuration / 2);

        // Assert — 상태가 FallingAsleep 그대로인지 확인
        Assert.Equal(HouseState.FallingAsleep, house.State);
    }

    // Sleeping일 때 OnTick 테스트
    [Fact]
    public void OnTick_AboveThreshold_WakingUp()
    {
        // Arrange — 집을 Sleeping 상태로 준비
        House house = HouseIn(HouseState.Sleeping);

        // Act — 임계값만큼 dt 누적
        house.OnTick(House.SleepingDuration);

        // Assert — 상태가 WakingUp인지 확인
        Assert.Equal(HouseState.WakingUp, house.State);
    }

    [Fact]
    public void OnTick_BelowThreshold_Sleeping()
    {
        // Arrange — 집을 Sleeping 상태로 준비
        House house = HouseIn(HouseState.Sleeping);

        // Act — 임계값보다 적게 dt 누적
        house.OnTick(House.SleepingDuration / 2);

        // Assert — 상태가 Sleeping인지 확인
        Assert.Equal(HouseState.Sleeping, house.State);
    }

    // WakingUp일 때 OnTick 테스트
    [Fact]
    public void OnTick_AboveThreshold_ConvertAwake()
    {
        // Arrange — 집을 WakingUp 상태로 준비
        House house = HouseIn(HouseState.WakingUp);

        // Act — 임계값만큼 dt 누적
        house.OnTick(House.WakingUpDuration);

        // Assert — 상태가 Awake인지 확인
        Assert.Equal(HouseState.Awake, house.State);
    }

    [Fact]
    public void OnTick_BelowThreshold_WakingUp()
    {
        // Arrange — 집을 WakingUp 상태로 준비
        House house = HouseIn(HouseState.WakingUp);

        // Act — 임계값보다 적게 dt 누적
        house.OnTick(House.WakingUpDuration / 2);

        // Assert — 상태가 WakingUp인지 확인
        Assert.Equal(HouseState.WakingUp, house.State);
    }
}
