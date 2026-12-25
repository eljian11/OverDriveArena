/*
 * EngineModuleView
 * ----------------
 * Purpose: Visual view for engine and thruster modules.
 * Usage:   Manages exhaust particle systems and speed-reactive visual cues
 *          driven by the rig's current velocity or boost state.
 */

using UnityEngine;

namespace Project.Scripts.Rigs.Modules.View
{
    public sealed class EngineModuleView : RigModuleView
    {
        [Header("Exhaust VFX")]
        [SerializeField] private ParticleSystem[] _exhaustParticles;
        [SerializeField] private float _minEmissionRate = 5f;
        [SerializeField] private float _maxEmissionRate = 40f;

        public void UpdateThrottleVisuals(float normalizedSpeed, bool isDrifting)
        {
            if (this._exhaustParticles == null)
            {
                return;
            }

            float clamped = Mathf.Clamp01(normalizedSpeed);
            float targetRate = Mathf.Lerp(this._minEmissionRate, this._maxEmissionRate, clamped);

            if (isDrifting)
            {
                targetRate *= 1.35f;
            }

            for (int i = 0; i < this._exhaustParticles.Length; i++)
            {
                ParticleSystem ps = this._exhaustParticles[i];
                if (ps == null)
                {
                    continue;
                }

                ParticleSystem.EmissionModule emission = ps.emission;
                emission.rateOverTime = targetRate;
            }
        }
    }
}