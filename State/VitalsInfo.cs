using ExileCore2.PoEMemory.Components;

namespace ReAgent.State;

[Api]
public class VitalsInfo
{
    [Api]
    public Vital HP { get; }

    [Api]
    public Vital ES { get; }

    [Api]
    public Vital Mana { get; }
    
    [Api]
    public Vital Ward { get; }

    [Api]
    public Vital Darkness { get; }

    public VitalsInfo(Life lifeComponent)
    {
        HP = Vital.From(lifeComponent.Health);
        ES = Vital.From(lifeComponent.EnergyShield);
        Mana = Vital.From(lifeComponent.Mana);
        Ward = Vital.From(lifeComponent.Ward);
        Darkness = Vital.From(lifeComponent.Darkness);
    }
}