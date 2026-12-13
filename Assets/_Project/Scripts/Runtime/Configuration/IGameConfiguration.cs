using WheelOfFortune.Data;
using WheelOfFortune.Gameplay;

namespace WheelOfFortune.Configuration
{
    public interface IGameConfiguration
    {
        RewardDefinition GetDefinition(RewardModel reward);
        WheelDefinition GetDefinition(WheelModel wheel);
        ZoneTypeDefinition GetDefinition(ZoneTypeModel zoneType);
        ZoneTypeModel GetZoneType(ZoneTypeDefinition definition);
        ZoneTypeModel GetZoneType(int zone);
        int GetNextZoneOfType(int fromZone, ZoneTypeModel zoneType);
    }
}
