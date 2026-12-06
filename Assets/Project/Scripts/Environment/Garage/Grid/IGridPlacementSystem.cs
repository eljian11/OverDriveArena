using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Environment.Garage.Grid
{
    public interface IGridPlacementSystem
    {
        float TileSize { get; }
        void Initialize(ref Dictionary<Vector2Int, CellData> grid, float tileSize, Vector3 gridOrigin);
        Vector2Int WorldToGridPosition(Vector3 worldPosition);
        Vector3 CellToWorldPosition(Vector2Int cellPos);
        bool IsAreaAvailable(Vector2Int originCell, Vector2Int size);
        void OccupyCell(Vector2Int cell, GameObject objectToOccupy);
        void UpdateGrid();
    }
}