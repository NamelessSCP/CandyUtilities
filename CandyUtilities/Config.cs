using InventorySystem.Items.Usables.Scp330;
using PlayerRoles;
using System.ComponentModel;

namespace CandyUtilities;

public sealed class Config
{
    /// <summary>
    /// If selected, will use base-game defaults.
    /// </summary>
    public const int SeverLimitDefault = -1;

    /// <summary>
    /// If selected, will allow infinite candies.
    /// </summary>
    public const int SeverLimitInfinite = -2;

    [Description("Changes the candy weights of the base-game candies in the pool. This is not a % and acts similiarly to a multiplier, 2 being twice as common and 0 never being picked.")]
    public Dictionary<CandyKindID, int>? CandyWeightAdjustments { get; set; } = new()
    {
        { CandyKindID.None, 0 }
    };
    
    [Description("Percent chance of getting pink candy from bowl. This will be checked *after* the original weight is checked and will override the original candy picked")]
    public ushort PinkChance { get; set; } = 3;

    [Description("Set how many candies everyone can take, -1 will result in default behaviour, -2 will be infinite")]
    public int GlobalSeverLimit { get; set; } = SeverLimitDefault;

    [Description("Set how many candies a role needs to pick up before hand is severed - Overrides GlobalSeverLimit, -1 results in default behaviour, -2 will be infinite")]
    public Dictionary<RoleTypeId, int> SeverCounts { get; set; } = new()
    {
        { RoleTypeId.None, 3 },
    };
}