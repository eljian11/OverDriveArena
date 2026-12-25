/*
 * HardPointSlotType
 * -----------------
 * Purpose: Categorizes valid attachment sockets on a rig chassis.
 * Usage:   Used by RigHardPoint (to restrict what can mount to a socket),
 *          RigPartDefinition (to declare where a part fits), and
 *          RigAssembler / Garage filtering (to enforce loadout compatibility).
 */

namespace Project.Scripts.Rigs.Core.Model
{
    public enum HardPointSlotType
    {
        Weapon = 0,
        Engine = 1,
        Armor = 2,
        Utility = 3
    }
}