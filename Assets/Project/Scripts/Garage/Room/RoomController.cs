using Project.Scripts.Garage.Grid;
using Project.Scripts.Garage.Room.RoomItems;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Project.Scripts.Garage.Room
{
    public sealed class RoomController : MonoBehaviour, IRoomController
    {
        [Header("References")]
        [SerializeField] private GridManager _gridManager;
        [SerializeField] private RoomItemPlacementHandler _placementHandler;
        [SerializeField] private LayerMask _floorLayer;

        private IObjectResolver _resolver;
        private RoomItemData _activeRoomItemData;
        private Camera _mainCamera;

        public bool IsPlacing { get; private set; }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this._resolver = resolver;
        }

        private void Awake()
        {
            this._mainCamera = Camera.main;
        }

        public void BeginPlacement(RoomItemData roomItemData)
        {
            if (roomItemData == null) return;

            this._activeRoomItemData = roomItemData;
            this.IsPlacing = true;
            this._gridManager.IsEditMode(true);
            this._placementHandler.Initialize(roomItemData);
        }

        private void Update()
        {
            if (!this.IsPlacing) return;

            if (Input.GetKeyDown(KeyCode.R))
            {
                this._placementHandler.RotateItem();
            }

            var ray = this._mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, 100f))
            {
                bool hitFloor = ((1 << hit.collider.gameObject.layer) & this._floorLayer.value) != 0;

                if (!hitFloor)
                {
                    this._placementHandler.UpdateGhostPositionAndColor(
                        hit.point,
                        this._gridManager.GridPlacementSystem.TileSize,
                        false
                    );
                    return;
                }

                var placementSystem = this._gridManager.GridPlacementSystem;
                Vector2Int currentSize = this._placementHandler.GetCurrentSize();
                Quaternion rotation = this._placementHandler.GetCurrentRotation();

                Vector2Int originCell = placementSystem.WorldToGridPosition(hit.point);
                bool canPlace = placementSystem.IsAreaAvailable(originCell, currentSize);
                Vector3 bottomLeftPos = placementSystem.CellToWorldPosition(originCell);

                this._placementHandler.UpdateGhostPositionAndColor(bottomLeftPos, placementSystem.TileSize, canPlace);

                if (Input.GetMouseButtonDown(0) && canPlace)
                {
                    ConfirmPlacement(originCell, currentSize, rotation, this._placementHandler.RotationStep);
                }
            }

            if (Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
            }
        }

        private void ConfirmPlacement(Vector2Int originCell, Vector2Int size, Quaternion rotation, int rotationStep)
        {
            var placementSystem = this._gridManager.GridPlacementSystem;
            var bottomLeftPos = placementSystem.CellToWorldPosition(originCell);
            float tileSize = placementSystem.TileSize;

            Vector3 gridCenterOffset = new Vector3(
                size.x * tileSize * 0.5f,
                0f,
                size.y * tileSize * 0.5f
            );
            Vector3 spawnPosition = bottomLeftPos + gridCenterOffset;

            // VContainer injects all [Inject] methods on the spawned item and its children
            GameObject permanentFurniture = this._resolver.Instantiate(
                this._activeRoomItemData.prefab,
                spawnPosition,
                rotation
            );

            if (permanentFurniture.TryGetComponent(out RoomItemView itemView))
            {
                itemView.Initialize(this._activeRoomItemData, originCell, rotationStep);
            }

            for (var x = 0; x < size.x; x++)
            {
                for (var z = 0; z < size.y; z++)
                {
                    var targetCell = new Vector2Int(originCell.x + x, originCell.y + z);
                    placementSystem.OccupyCell(targetCell, permanentFurniture);
                }
            }

            this._gridManager.GridVisualizer.UpdateGrid();
            CancelPlacement();
        }

        private void CancelPlacement()
        {
            this.IsPlacing = false;
            this._placementHandler.CleanupGhost();
            this._gridManager.IsEditMode(false);
        }
    }
}