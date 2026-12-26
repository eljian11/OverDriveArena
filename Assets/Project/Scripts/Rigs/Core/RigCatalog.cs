/*
 * RigCatalog
 * ----------
 * Purpose: Central ScriptableObject registry indexing all chassis and rig parts.
 * Usage:   Used by the Garage UI, crafting/inventory systems, and RigAssembler
 *          to look up definitions by ID or filter available parts by HardPointSlotType.
 */

using System.Collections.Generic;
using Project.Scripts.Rigs.Chassis;
using Project.Scripts.Rigs.Core.Model;
using UnityEngine;

namespace Project.Scripts.Rigs.Core
{
    [CreateAssetMenu(fileName = "RigCatalog", menuName = "Overdrive/Rigs/Rig Catalog")]
    public sealed class RigCatalog : ScriptableObject
    {
        [Header("Registered Assets")]
        [SerializeField] private List<ChassisDefinition> _chassisDefinitions = new();
        [SerializeField] private List<RigPartDefinition> _partDefinitions = new();

        public IReadOnlyList<ChassisDefinition> ChassisDefinitions => this._chassisDefinitions;
        public IReadOnlyList<RigPartDefinition> PartDefinitions => this._partDefinitions;

        public ChassisDefinition GetChassisById(string chassisId)
        {
            if (string.IsNullOrEmpty(chassisId))
            {
                return null;
            }

            for (int i = 0; i < this._chassisDefinitions.Count; i++)
            {
                ChassisDefinition chassis = this._chassisDefinitions[i];
                if (chassis != null && chassis.chassisId == chassisId)
                {
                    return chassis;
                }
            }

            return null;
        }

        public RigPartDefinition GetPartById(string partId)
        {
            if (string.IsNullOrEmpty(partId))
            {
                return null;
            }

            for (int i = 0; i < this._partDefinitions.Count; i++)
            {
                RigPartDefinition part = this._partDefinitions[i];
                if (part != null && part.partId == partId)
                {
                    return part;
                }
            }

            return null;
        }

        public List<RigPartDefinition> GetPartsBySlotType(HardPointSlotType slotType)
        {
            List<RigPartDefinition> results = new();

            for (int i = 0; i < this._partDefinitions.Count; i++)
            {
                RigPartDefinition part = this._partDefinitions[i];
                if (part != null && part.slotType == slotType)
                {
                    results.Add(part);
                }
            }

            return results;
        }
    }
}