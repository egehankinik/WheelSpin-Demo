namespace WheelOfFortune.Gameplay
{
    public interface IGameSession
    {
        int CurrentZone { get; }
        SessionState State { get; }
        ZoneTypeModel CurrentZoneType { get; }
        WheelModel CurrentWheel { get; }
        bool IsSpinAllowed { get; }
        bool IsLeaveAllowed { get; }
        bool IsReviveAllowed { get; }
        int CurrentReviveCost { get; }

        int GetSliceAmount(int sliceIndex);
        bool TryStartRun();
        bool TryBeginSpin(out SpinResult result);
        void CompleteSpin();
        bool TryLeave();
        bool TryRevive();
        bool TryGiveUp();
    }
}
