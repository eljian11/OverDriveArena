/*
 * UtilityModuleView
 * -----------------
 * Purpose: Visual view for auxiliary utility modules (scanners, magnets, field emitters).
 * Usage:   Exposes an effect anchor and toggleable VFX root for active or passive
 *          utility behaviors attached to a rig hardpoint.
 */

using UnityEngine;

namespace Project.Scripts.Rigs.Modules.View
{
    public sealed class UtilityModuleView : RigModuleView
    {
        [Header("Utility Visuals")]
        [SerializeField] private Transform _effectAnchor;
        [SerializeField] private GameObject _activeEffectObject;

        public Transform EffectAnchor => this._effectAnchor != null ? this._effectAnchor : this.transform;
        public bool IsEffectActive { get; private set; }

        public void SetEffectActive(bool active)
        {
            this.IsEffectActive = active;

            if (this._activeEffectObject != null)
            {
                this._activeEffectObject.SetActive(active);
            }
        }
    }
}