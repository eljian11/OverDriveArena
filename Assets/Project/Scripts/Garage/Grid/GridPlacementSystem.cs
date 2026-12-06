using System.Collections.Generic;
using Project.Scripts.Environment.Garage;
using Project.Scripts.Environment.Garage.Grid;
using UnityEngine;

namespace Project.Scripts.Garage.Grid
{
    public sealed class GridPlacementSystem : IGridPlacementSystem
    {
        private float _tileSize = 1f;
        private Vector3 _gridOrigin = Vector3.zero;
        private Dictionary<Vector2Int, CellData> _grid = new();
        public float TileSize => this._tileSize;
        
        public void Initialize(ref Dictionary<Vector2Int, CellData> grid, float tileSize, Vector3 gridOrigin)
        {
            this._grid = grid;
            this._tileSize = tileSize;
            this._gridOrigin = gridOrigin;
        }

        public Vector2Int WorldToGridPosition(Vector3 worldPosition)
        {
            var localPos = worldPosition - this._gridOrigin;
            var x = Mathf.FloorToInt(localPos.x / this._tileSize);
            var z = Mathf.FloorToInt(localPos.z / this._tileSize);

            return new Vector2Int(x, z);
        }

        public Vector3 CellToWorldPosition(Vector2Int cellPos)
        {
            var x = this._gridOrigin.x + (cellPos.x * this._tileSize);
            var z = this._gridOrigin.z + (cellPos.y * this._tileSize);

            return new Vector3(x, this._gridOrigin.y, z);
        }

        public bool IsAreaAvailable(Vector2Int originCell, Vector2Int size)
        {
            for (var x = 0; x < size.x; x++)
            for (var z = 0; z < size.y; z++)
            {
                var targetCell = new Vector2Int(originCell.x + x, originCell.y + z);

                if (!IsCellWithinBounds(targetCell) || !IsCellFree(targetCell))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsCellFree(Vector2Int cellPos)
        {
            if (this._grid.TryGetValue(cellPos, out var cell))
            {
                return !cell.IsOccupied;
            }
            
            return false;
        }

        private bool IsCellWithinBounds(Vector2Int cellPos)
        {
            return this._grid.ContainsKey(cellPos);
        }

        public void OccupyCell(Vector2Int cell, GameObject objectToOccupy)
        {
            if (this._grid.TryGetValue(cell, out var cellData))
            {
                cellData.IsOccupied = true;
                cellData.OccupyingObject = objectToOccupy;
            }
        }

        public void UpdateGrid()
        {
        }
    }
}