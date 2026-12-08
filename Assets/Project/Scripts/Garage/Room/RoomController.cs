using Project.Scripts.Garage.Grid;
using Project.Scripts.Garage.Room.RoomItems;
using UnityEngine;

namespace Project.Scripts.Garage.Room 
{
    public sealed class RoomController : MonoBehaviour, IRoomController
    {
        public static RoomController Instance { get; private set; }
        
        [Header("References")] 
        [SerializeField] private GridManager gridManager;
        [SerializeField] private RoomItemPlacementHandler placementHandler;
        [SerializeField] private LayerMask floorLayer;

        private RoomItemData _activeRoomItemData;
        public bool IsPlacing = false;
        
        private Camera _mainCamera;

        private void Awake()
        {
            this._mainCamera = Camera.main;
            Instance = this;
        }

        public void BeginPlacement(RoomItemData roomItemData)
        {
            if (roomItemData == null)
            {
                return;
            }

            this._activeRoomItemData = roomItemData;
            this.IsPlacing = true;
            this.gridManager.IsEditMode(true);
            this.placementHandler.Initialize(roomItemData);
        }

        private void Update()
        {
            if (!this.IsPlacing)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                this.placementHandler.RotateItem();
            }

            var ray = this._mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, 100f))
            {
                bool hitFloor = ((1 << hit.collider.gameObject.layer) & this.floorLayer.value) != 0;

                if (!hitFloor)
                {
                    this.placementHandler.UpdateGhostPositionAndColor(hit.point, this.gridManager.GridPlacementSystem.TileSize, false);
                    return;
                }

                var placementSystem = this.gridManager.GridPlacementSystem;
                Vector2Int currentSize = this.placementHandler.GetCurrentSize();
                Quaternion rotation = this.placementHandler.GetCurrentRotation();

                Vector2Int originCell = placementSystem.WorldToGridPosition(hit.point);
                bool canPlace = placementSystem.IsAreaAvailable(originCell, currentSize);
                Vector3 bottomLeftPos = placementSystem.CellToWorldPosition(originCell);

                this.placementHandler.UpdateGhostPositionAndColor(bottomLeftPos, placementSystem.TileSize, canPlace);

                if (Input.GetMouseButtonDown(0) && canPlace)
                {
                    ConfirmPlacement(originCell, currentSize, rotation);
                }
            }

            if (Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
            }
        }

        private void ConfirmPlacement(Vector2Int originCell, Vector2Int size, Quaternion rotation)
        {
            var placementSystem = this.gridManager.GridPlacementSystem;
            var bottomLeftPos = placementSystem.CellToWorldPosition(originCell);
            float tileSize = placementSystem.TileSize;
    
            Vector3 gridCenterOffset = new Vector3(
                size.x * tileSize * 0.5f,
                0f,
                size.y * tileSize * 0.5f
            );
            Vector3 spawnPosition = bottomLeftPos + gridCenterOffset;
    
            GameObject permanentFurniture = Instantiate(this._activeRoomItemData.prefab, spawnPosition, rotation);

            for (var x = 0; x < size.x; x++)
            {
                for (var z = 0; z < size.y; z++)
                {
                    var targetCell = new Vector2Int(originCell.x + x, originCell.y + z);
                    placementSystem.OccupyCell(targetCell, permanentFurniture);
                }
            }
    
            this.gridManager.GridVisualizer.UpdateGrid();
            CancelPlacement();
        }

        private void CancelPlacement()
        {
            this.IsPlacing = false;
            this.placementHandler.CleanupGhost();
            this.gridManager.IsEditMode(false);
        }
    }
}