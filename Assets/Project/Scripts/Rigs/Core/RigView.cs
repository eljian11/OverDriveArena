/*
 * RigView
 * -------
 * Purpose: Root MonoBehaviour representing the physical rig instance in the scene.
 * Usage:   Holds references to the chassis visual root, physics body, and all
 *          RigHardPoint sockets so RigAssembler and RigController can inspect
 *          and manipulate the assembled rig without fragile Transform lookups.
 */

using System.Collections.Generic;
using Project.Scripts.Rigs.Core.Model;
using UnityEngine;

namespace Project.Scripts.Rigs.Core
{
    public sealed class RigView : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private Transform _chassisRoot;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private RigHardPoint[] _hardPoints;

        public Transform ChassisRoot => this._chassisRoot != null ? this._chassisRoot : this.transform;
        public Rigidbody Rigidbody => this._rigidbody;
        public IReadOnlyList<RigHardPoint> HardPoints => this._hardPoints;

        public void CacheHardPoints()
        {
            this._hardPoints = GetComponentsInChildren<RigHardPoint>(true);
        }

        public RigHardPoint FindHardPoint(string socketId)
        {
            if (this._hardPoints == null)
            {
                return null;
            }

            for (int i = 0; i < this._hardPoints.Length; i++)
            {
                if (this._hardPoints[i] != null && this._hardPoints[i].SocketId == socketId)
                {
                    return this._hardPoints[i];
                }
            }

            return null;
        }

        public RigHardPoint FindFirstAvailableHardPoint(HardPointSlotType slotType)
        {
            if (this._hardPoints == null)
            {
                return null;
            }

            for (int i = 0; i < this._hardPoints.Length; i++)
            {
                RigHardPoint hp = this._hardPoints[i];
                if (hp != null && hp.SlotType == slotType && !hp.IsOccupied)
                {
                    return hp;
                }
            }

            return null;
        }
    }
}