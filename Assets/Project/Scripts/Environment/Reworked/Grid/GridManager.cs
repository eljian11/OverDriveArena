using System.Collections.Generic;
using Project.Scripts.Room.Reworked;
using UnityEngine;

namespace Project.Scripts.Environment.Reworked.Grid
{
    public sealed class GridManager : MonoBehaviour
    {
        [SerializeField] private MeshFilter _meshFilter;
        [SerializeField] private Vector2Int _gridSize = new(10, 10);
        [SerializeField] private float _tileSize = 1f;

        [Header("Grid Origin")]
        [SerializeField] private bool _useCustomOrigin = false;
        [SerializeField] private Vector3 _customOrigin = Vector3.zero;

#if UNITY_EDITOR
        [Header("Editor Gizmos")]
        [SerializeField] private bool _showGizmos = true;
        [SerializeField] private Color _originColor = Color.yellow;
        [SerializeField] private Color _gridLineColor = new(0.2f, 0.9f, 0.4f, 0.8f);
        [SerializeField] private Color _gridFillColor = new(0.2f, 0.9f, 0.4f, 0.12f);
#endif
        
        public IGridPlacementSystem GridPlacementSystem => this._gridPlacementSystem;
        public IGridVisualizer GridVisualizer => this._gridVisualizer;
        
        private IGridPlacementSystem _gridPlacementSystem = new EmptyGridPlacementSystem(); 
        private IGridVisualizer _gridVisualizer = new EmptyGridVisualizer(); 
        private IGridCreation _gridCreation = new EmptyGridCreation();

        private Vector3 GetOrigin()
        {
            return this._useCustomOrigin ? this._customOrigin : this.transform.position;
        }

        private void Awake()
        {
            var origin = GetOrigin();

            this._gridPlacementSystem = new GridPlacementSystem();
            this._gridCreation = new GridCreation(this._gridSize);
            this._gridVisualizer = new GridVisualizer();

            var grids = CreateGrid();

            this._gridPlacementSystem.Initialize(ref grids, this._tileSize, origin);
            this._gridVisualizer.Initialize(ref grids, this._tileSize, origin, this._meshFilter);
        }

        private Dictionary<Vector2Int, CellData> CreateGrid()
        {
            return this._gridCreation.CreateGrid();
        }

        public void IsEditMode(bool isEditMode)
        {
            this._gridVisualizer.SetVisibility(isEditMode);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!this._showGizmos || this._gridSize.x <= 0 || this._gridSize.y <= 0 || this._tileSize <= 0f)
            {
                return;
            }

            var origin = GetOrigin();
            var totalWidth = this._gridSize.x * this._tileSize;
            var totalDepth = this._gridSize.y * this._tileSize;

            // 1. Origin marker at cell (0, 0)
            Gizmos.color = this._originColor;
            Gizmos.DrawSphere(origin, this._tileSize * 0.15f);

            // 2. Translucent floor footprint
            var center = origin + new Vector3(totalWidth * 0.5f, 0.005f, totalDepth * 0.5f);
            var boundsSize = new Vector3(totalWidth, 0.01f, totalDepth);
            Gizmos.color = this._gridFillColor;
            Gizmos.DrawCube(center, boundsSize);

            // 3. Individual cell grid lines
            Gizmos.color = this._gridLineColor;
            var yOffset = origin.y + 0.01f;

            for (var x = 0; x <= this._gridSize.x; x++)
            {
                var xPos = origin.x + (x * this._tileSize);
                Gizmos.DrawLine(
                    new Vector3(xPos, yOffset, origin.z),
                    new Vector3(xPos, yOffset, origin.z + totalDepth)
                );
            }

            for (var z = 0; z <= this._gridSize.y; z++)
            {
                var zPos = origin.z + (z * this._tileSize);
                Gizmos.DrawLine(
                    new Vector3(origin.x, yOffset, zPos),
                    new Vector3(origin.x + totalWidth, yOffset, zPos)
                );
            }
        }
#endif
    }
}