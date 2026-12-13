namespace WheelOfFortune.Gameplay
{
    public interface IZoneRules
    {
        bool CanLeaveFrom(ZoneTypeModel zoneType);
        ZoneTypeModel GetZoneType(int zone);
        WheelModel GetWheel(int zone);
        int GetNextZoneOfType(int fromZone, ZoneTypeModel zoneType);
        int GetScaledAmount(int baseAmount, int zone);
    }
}
