using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    public sealed class RoomItemPlacementHandler : MonoBehaviour
    {
        [SerializeField] private ItemPlacementGhost _ghost = new();

        private RoomItemData _currentRoomItemData;
        private int _rotationStep = 0;
        private GameObject _activeItem;
        public int RotationStep => this._rotationStep;
        
        public void Initialize(RoomItemData data)
        {
            this._currentRoomItemData = data;
            this._rotationStep = 0;

            CleanupGhost();

            if (this._currentRoomItemData != null && this._currentRoomItemData.prefab != null)
            {
                this._activeItem = Instantiate(this._currentRoomItemData.prefab);
                DisableColliders(this._activeItem);
                this._ghost.Initialize(this._activeItem);
            }
        }

        public Vector2Int GetCurrentSize()
        {
            if (this._currentRoomItemData == null) return new Vector2Int(1, 1);

            if (this._rotationStep % 2 == 1)
            {
                return new Vector2Int(this._currentRoomItemData.Size.y, this._currentRoomItemData.Size.x);
            }

            return this._currentRoomItemData.Size;
        }
        
        public Quaternion GetCurrentRotation()
        {
            return Quaternion.Euler(0, this._rotationStep * 90f, 0);
        }

        public void RotateItem()
        {
            this._rotationStep = (this._rotationStep + 1) % 4;
        }

        public void UpdateGhostPositionAndColor(Vector3 bottomLeftWorldPos, float tileSize, bool isValid)
        {
            if (this._activeItem == null || this._currentRoomItemData == null) return;

            Vector2Int currentSize = GetCurrentSize();
            Quaternion currentRot = GetCurrentRotation();

            Vector3 gridCenterOffset = new Vector3(
                currentSize.x * tileSize * 0.5f,
                0f,
                currentSize.y * tileSize * 0.5f
            );

            this._activeItem.transform.position = bottomLeftWorldPos + gridCenterOffset;
            this._activeItem.transform.rotation = currentRot;

            this._ghost.UpdateGhostState(isValid);
        }

        public void CleanupGhost()
        {
            this._ghost.CleanupMaterials();

            if (this._activeItem != null)
            {
                Destroy(this._activeItem);
                this._activeItem = null;
            }
        }

        private static void DisableColliders(GameObject target)
        {
            var colliders = target.GetComponentsInChildren<Collider>(true);
            for (var i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }
    }
}