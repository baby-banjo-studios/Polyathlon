using UnityEngine;

public class BackSentryItem : Item
{
    public override ItemType ItemType { get => ItemType.BackSentry; }
    private bool used = false;
    public override void Pickup(Racer racer)
    {
        base.Pickup(racer);
    }

    public override void Use(Racer racer)
    {
        //if (!used)
        {
            //used = true;
            BackSentryObject sentryObj = racer.BackpackMount.backSentry;
            //sentryObj.target = RaceManager.GetClosestRacerAheadOfThisOne(racer);
            sentryObj.Initialize(racer);

            racer.EquipItem(null);
        }
    }
}
