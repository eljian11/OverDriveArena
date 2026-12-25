/*
 * WeaponModuleView
 * ----------------
 * Purpose: Visual and anchor view for mounted weapon modules.
 * Usage:   Exposes turret pivot and muzzle anchors for WeaponBase / bullet spawning,
 *          and handles aiming rotation and firing recoil/animation feedback.
 */

using UnityEngine;

namespace Project.Scripts.Rigs.Modules.View
{
    public sealed class WeaponModuleView : RigModuleView
    {
        [Header("Weapon Anchors")]
        [SerializeField] private Transform _turretPivot;
        [SerializeField] private Transform[] _muzzleAnchors;

        [Header("Feedback")]
        [SerializeField] private ParticleSystem[] _muzzleFlashes;

        public Transform TurretPivot => this._turretPivot != null ? this._turretPivot : this.transform;
        public Transform[] MuzzleAnchors => this._muzzleAnchors;

        public void AimAt(Vector3 worldTarget)
        {
            Vector3 direction = worldTarget - this.TurretPivot.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                this.TurretPivot.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }

        public void PlayFireFeedback()
        {
            if (this._muzzleFlashes == null)
            {
                return;
            }

            for (int i = 0; i < this._muzzleFlashes.Length; i++)
            {
                if (this._muzzleFlashes[i] != null)
                {
                    this._muzzleFlashes[i].Play();
                }
            }
        }
    }
}