using System.Collections.Generic;
using Project.Scripts.Environment.Garage;
using UnityEngine;

namespace Project.Scripts.Garage.Grid.Empty_Implementation
{
    public sealed class EmptyGridVisualizer : IGridVisualizer
    {
        public void Initialize(ref Dictionary<Vector2Int, CellData> grid, float tileSize, Vector3 gridOrigin, MeshFilter meshFilter) { }

        public void SetVisibility(bool isVisible) { }

        public void UpdateGrid() { }
    }
}