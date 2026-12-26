/*
 * ChassisDefinition
 * -----------------
 * Purpose: Static ScriptableObject defining a ground rig chassis asset.
 * Usage:   Created in the Unity Editor and indexed by RigCatalog. Holds the base
 *          ChassisView prefab, default RigStatBlock, and expected socket layout.
 */

using Project.Scripts.Rigs.Chassis.View;
using Project.Scripts.Rigs.Controls.Model;
using UnityEngine;

namespace Project.Scripts.Rigs.Chassis
{
    [CreateAssetMenu(fileName = "Chassis", menuName = "Overdrive/Rigs/Chassis Definition")]
    public sealed class ChassisDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string chassisId;
        public string displayName;
        [TextArea(2, 4)] public string description;
        public Sprite icon;

        [Header("Prefab & Sockets")]
        public ChassisView chassisPrefab;
        public ChassisConfig[] socketConfigurations;

        [Header("Base Stats")]
        public RigStatBlock baseStats;
    }
}