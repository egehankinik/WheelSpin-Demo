namespace WheelOfFortune.Gameplay
{
    public sealed class BombSliceModel : SliceModel
    {
        public override int GetAmount(ZoneRules rules, int zone)
        {
            return 0;
        }

        public override void Resolve(ISpinOutcomeReceiver receiver, int amount)
        {
            receiver.HitBomb();
        }
    }
}
