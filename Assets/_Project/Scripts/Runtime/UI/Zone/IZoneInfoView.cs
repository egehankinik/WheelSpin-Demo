using System;
using WheelOfFortune.Data;

namespace WheelOfFortune.UI.Zone
{
    public interface IZoneInfoView
    {
        void Show(Func<ZoneTypeDefinition, int> nextZoneOfType);
    }
}
