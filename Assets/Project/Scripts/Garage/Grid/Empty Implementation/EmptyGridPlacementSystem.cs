using System.Collections.Generic;
using Project.Scripts.Environment.Garage;
using UnityEngine;

namespace Project.Scripts.Garage.Grid.Empty_Implementation
{
    public sealed class EmptyGridPlacementSystem : IGridPlacementSystem
    {
        public float TileSize => 1f;
        
        public void Initialize(ref Dictionary<Vector2Int, CellData> grid, float tileSize, Vector3 gridOrigin) { }

        public Vector2Int WorldToGridPosition(Vector3 worldPosition)
        {
            return new Vector2Int();
        }

        public Vector3 CellToWorldPosition(Vector2Int cellPos)
        {
            return new Vector3();
        }

        public bool IsAreaAvailable(Vector2Int originCell, Vector2Int size)
        {
            return false;
        }

        public void OccupyCell(Vector2Int cell, GameObject objectToOccupy) { }

        public void UpdateGrid() { }
    }
}