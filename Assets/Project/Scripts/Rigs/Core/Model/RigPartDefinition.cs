/*
 * RigPartDefinition
 * -----------------
 * Purpose: Static ScriptableObject definition for any attachable rig module/part.
 * Usage:   Created as an asset in the Unity Editor and indexed by RigCatalog.
 *          Holds metadata, slot compatibility, stat modifiers, and the view prefab
 *          that RigAssembler instantiates onto a matching RigHardPoint socket.
 */

using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Modules.View;
using UnityEngine;

namespace Project.Scripts.Rigs.Core.Model
{
    [CreateAssetMenu(fileName = "NewRigPart", menuName = "Overdrive/Rigs/Part Definition")]
    public sealed class RigPartDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string partId;
        public string displayName;
        [TextArea(2, 4)] public string description;
        public Sprite icon;

        [Header("Compatibility & Visuals")]
        public HardPointSlotType slotType;
        public RigModuleView viewPrefab;

        [Header("Stats")]
        public RigStatBlock statModifiers;
    }
}