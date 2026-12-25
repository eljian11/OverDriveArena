/*
 * RigModuleView
 * -------------
 * Purpose: Base MonoBehaviour view for all attachable rig modules.
 * Usage:   Implements IRigModule so RigAssembler and RigController can mount,
 *          tick, query stats, and detach any module uniformly. Subclasses
 *          (Weapon, Engine, Armor, Utility) override hooks for visual feedback.
 */

using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Core;
using Project.Scripts.Rigs.Core.Interface;
using Project.Scripts.Rigs.Core.Model;
using UnityEngine;

namespace Project.Scripts.Rigs.Modules.View
{
    public class RigModuleView : MonoBehaviour, IRigModule
    {
        protected RigContext Context { get; private set; }

        public RigPartDefinition Definition { get; private set; }
        public HardPointSlotType SlotType => this.Definition != null ? this.Definition.slotType : HardPointSlotType.Utility;

        public virtual RigStatBlock GetStatContribution()
        {
            return this.Definition != null ? this.Definition.statModifiers : RigStatBlock.Zero;
        }

        public virtual void Initialize(RigContext context, RigPartDefinition definition)
        {
            this.Context = context;
            this.Definition = definition;
        }

        public virtual void Tick(float deltaTime)
        {
        }

        public virtual void Detach()
        {
            this.Context = null;
            Destroy(this.gameObject);
        }
    }
}