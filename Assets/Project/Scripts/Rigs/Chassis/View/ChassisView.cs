/*
 * ChassisView
 * -----------
 * Purpose: MonoBehaviour attached to a base vehicle chassis prefab.
 * Usage:   Exposes the chassis visual hierarchy, primary collider, physical bounds,
 *          and its RigHardPoint sockets. RigAssembler instantiates this under
 *          RigView.ChassisRoot and mounts modules onto the sockets it exposes.
 */

using System.Collections.Generic;
using Project.Scripts.Rigs.Core;
using UnityEngine;

namespace Project.Scripts.Rigs.Chassis.View
{
    public sealed class ChassisView : MonoBehaviour
    {
        [Header("Chassis Structure")]
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Collider _bodyCollider;
        [SerializeField] private RigHardPoint[] _hardPoints;

        [Header("Bounds")]
        [SerializeField] private Vector3 _fallbackBoundsSize = new(2f, 1.2f, 4f);

        public Transform VisualRoot => this._visualRoot != null ? this._visualRoot : this.transform;
        public Collider BodyCollider => this._bodyCollider;
        public IReadOnlyList<RigHardPoint> HardPoints => this._hardPoints;

        public Bounds PhysicalBounds => this._bodyCollider != null
            ? this._bodyCollider.bounds
            : new Bounds(this.transform.position, this._fallbackBoundsSize);

        private void Awake()
        {
            if (this._hardPoints == null || this._hardPoints.Length == 0)
            {
                CacheHardPoints();
            }
        }

        public void CacheHardPoints()
        {
            this._hardPoints = GetComponentsInChildren<RigHardPoint>(true);
        }
    }
}