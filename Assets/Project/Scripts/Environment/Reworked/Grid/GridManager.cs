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
        
        public IGridPlacementSystem GridPlacementSystem => this._gridPlacementSystem;
        public IGridVisualizer GridVisualizer => this._gridVisualizer;
        
        private IGridPlacementSystem _gridPlacementSystem = new EmptyGridPlacementSystem(); 
        private IGridVisualizer _gridVisualizer = new EmptyGridVisualizer(); 
        private IGridCreation _gridCreation = new EmptyGridCreation();

        private void Awake()
        {
            var origin = this._useCustomOrigin ? this._customOrigin : this.transform.position;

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
    }
}