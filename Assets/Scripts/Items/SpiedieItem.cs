using UnityEngine;

public class SpiedieItem : Item
{
    public override ItemType ItemType { get => ItemType.SpeedySauce; }
    public override void Pickup(Racer racer)
    {
        base.Pickup(racer);
    }

    public override void Use(Racer racer)
    {
        racer.SpeedBoost();
        racer.PlayMiscSound(soundWhenUsed);
        racer.EquipItem(null);
    }
}
