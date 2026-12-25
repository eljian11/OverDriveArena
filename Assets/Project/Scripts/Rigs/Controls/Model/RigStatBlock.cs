/*
 * RigStatBlock
 * ------------
 * Purpose: Holds numeric performance stats for a rig, chassis, or module modifier.
 * Usage:   Static parts store additive/base modifiers as a RigStatBlock.
 *          At runtime, RigAssembler / IRigStatProvider combines them into a single
 *          resolved stat block stored on RigContext for Simulation and Combat to read.
 */

using System;
using UnityEngine;

namespace Project.Scripts.Rigs.Controls.Model
{
    [Serializable]
    public struct RigStatBlock
    {
        [Header("Mobility")]
        public float maxSpeed;
        public float acceleration;
        public float handling;
        public float driftGrip;

        [Header("Survivability")]
        public float maxHealth;
        public float armor;
        public float mass;

        [Header("Offense & Utility")]
        public float damageMultiplier;
        public float fireRateMultiplier;
        public float pickupRadius;

        public static RigStatBlock Zero => default;

        public static RigStatBlock Combine(RigStatBlock a, RigStatBlock b)
        {
            return new RigStatBlock
            {
                maxSpeed = a.maxSpeed + b.maxSpeed,
                acceleration = a.acceleration + b.acceleration,
                handling = a.handling + b.handling,
                driftGrip = a.driftGrip + b.driftGrip,
                maxHealth = a.maxHealth + b.maxHealth,
                armor = a.armor + b.armor,
                mass = a.mass + b.mass,
                damageMultiplier = a.damageMultiplier + b.damageMultiplier,
                fireRateMultiplier = a.fireRateMultiplier + b.fireRateMultiplier,
                pickupRadius = a.pickupRadius + b.pickupRadius
            };
        }
    }
}