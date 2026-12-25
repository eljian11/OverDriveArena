/*
 * IRigModule
 * ----------
 * Purpose: Standard lifecycle and stat contract for every attachable rig module.
 * Usage:   Implemented by module views or runtime module behaviors.
 *          RigAssembler calls Initialize() when mounting the part onto a hardpoint,
 *          RigController ticks active modules via Tick(), and Detach() cleans up
 *          when swapping parts in the Garage or destroying the rig.
 */

using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Core.Model;

namespace Project.Scripts.Rigs.Core.Interface
{
    public interface IRigModule
    {
        RigPartDefinition Definition { get; }
        HardPointSlotType SlotType { get; }
        RigStatBlock GetStatContribution();

        void Initialize(RigContext context, RigPartDefinition definition);
        void Tick(float deltaTime);
        void Detach();
    }
}