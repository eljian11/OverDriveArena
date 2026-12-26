/*
 * ChassisConfig
 * -------------
 * Purpose: Serializable configuration entry describing a socket on a chassis.
 * Usage:   Stored inside ChassisDefinition.socketConfigurations so the Garage UI
 *          and RigAssembler know which hardpoints a chassis expects and whether
 *          a slot is required before deployment.
 */

using System;
using Project.Scripts.Rigs.Core.Model;

namespace Project.Scripts.Rigs.Chassis
{
    [Serializable]
    public sealed class ChassisConfig
    {
        public string socketId;
        public HardPointSlotType slotType;
        public bool isRequired;
    }
}