using System;
using WheelOfFortune.Data;

namespace WheelOfFortune.UI.Zone
{
    public interface IZoneBarView
    {
        void Initialize(Func<int, ZoneTypeDefinition> zoneTypeAt);
        void ShowZone(int zone);
    }
}
