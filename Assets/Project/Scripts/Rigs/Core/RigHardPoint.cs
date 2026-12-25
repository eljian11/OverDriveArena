/*
 * RigHardPoint
 * ------------
 * Purpose: Attachment socket placed on a chassis prefab defining where a module mounts.
 * Usage:   Exposes a socket ID, allowed HardPointSlotType, and mount Transform.
 *          RigAssembler reads these sockets from RigView, validates part compatibility,
 *          and parents instantiated RigModuleView prefabs to the anchor.
 */

using Project.Scripts.Rigs.Core.Model;
using Project.Scripts.Rigs.Modules.View;
using UnityEngine;

namespace Project.Scripts.Rigs.Core
{
    public sealed class RigHardPoint : MonoBehaviour
    {
        [Header("Socket Configuration")]
        [SerializeField] private string _socketId;
        [SerializeField] private HardPointSlotType _slotType;
        [SerializeField] private Transform _mountAnchor;

#if UNITY_EDITOR
        [Header("Editor Gizmos")]
        [SerializeField] private float _gizmoRadius = 0.2f;
#endif

        public string SocketId => this._socketId;
        public HardPointSlotType SlotType => this._slotType;
        public Transform MountAnchor => this._mountAnchor != null ? this._mountAnchor : this.transform;
        public RigModuleView AttachedModule { get; private set; }
        public bool IsOccupied => this.AttachedModule != null;

        public bool CanAccept(RigPartDefinition definition)
        {
            return definition != null && definition.slotType == this._slotType;
        }

        public void Attach(RigModuleView moduleView)
        {
            Detach();

            if (moduleView == null)
            {
                return;
            }

            this.AttachedModule = moduleView;
            Transform moduleTransform = moduleView.transform;
            moduleTransform.SetParent(this.MountAnchor, false);
            moduleTransform.localPosition = Vector3.zero;
            moduleTransform.localRotation = Quaternion.identity;
        }

        public RigModuleView Detach()
        {
            if (this.AttachedModule == null)
            {
                return null;
            }

            RigModuleView previous = this.AttachedModule;
            this.AttachedModule = null;
            return previous;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Color gizmoColor = this._slotType switch
            {
                HardPointSlotType.Weapon => Color.red,
                HardPointSlotType.Engine => Color.cyan,
                HardPointSlotType.Armor => Color.yellow,
                HardPointSlotType.Utility => Color.green,
                _ => Color.white
            };

            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(this.MountAnchor.position, this._gizmoRadius);
            Gizmos.DrawRay(this.MountAnchor.position, this.MountAnchor.forward * (this._gizmoRadius * 2f));
        }
#endif
    }
}