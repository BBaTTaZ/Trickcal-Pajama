namespace Game.Core
{
    public class House
    {
        public HouseState State { get; private set; }
        public const float FallAsleepDuration = 3f;
        public const float SleepingDuration = 10f;
        public const float WakingUpDuration = 2.5f;
        private float stateElapsed = 0;

        public House()
        {
            State = HouseState.Awake;
        }

        // 서버로부터 활성 지목을 받는 OnSelected() 메서드
        public void OnSelected()
        {
            switch (State)
            {
                case HouseState.Awake:
                    State = HouseState.FallingAsleep;
                    break;

                default:
                    // ToDo: 추후 버그 로그 작성 로직.
                    break;
            }
        }

        public void OnTick(float dt)
        {
            switch (State)
            {
                // FallingAsleep: dt 누적 및 임계 시 -> Sleeping
                case HouseState.FallingAsleep:
                    stateElapsed += dt;
                    if (stateElapsed >= FallAsleepDuration)
                    {
                        State = HouseState.Sleeping;
                        stateElapsed = 0;
                    }
                    break;

                // Sleeping: dt 누적 및 임계 시 -> WakingUp
                case HouseState.Sleeping:
                    stateElapsed += dt;
                    if (stateElapsed >= SleepingDuration)
                    {
                        State = HouseState.WakingUp;
                        stateElapsed = 0;
                    }
                    break;

                // Waking: dt 누적 및 임계 시 -> Awake
                case HouseState.WakingUp:
                    stateElapsed += dt;
                    if (stateElapsed >= WakingUpDuration)
                    {
                        State = HouseState.Awake;
                        stateElapsed = 0;
                    }
                    break;

                // Awake: 무시
                default:
                    break;
            }
        }

        // internal OR InternalsVisibleTo로 테스트 프로젝트에만 적용되는 메서드 제작 가능.
    }
}
