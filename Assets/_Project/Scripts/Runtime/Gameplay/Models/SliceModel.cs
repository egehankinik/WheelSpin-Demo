namespace WheelOfFortune.Gameplay
{
    public abstract class SliceModel
    {
        public abstract int GetAmount(IZoneRules rules, int zone);
        public abstract void Resolve(ISpinOutcomeReceiver receiver, int amount);
    }
}
