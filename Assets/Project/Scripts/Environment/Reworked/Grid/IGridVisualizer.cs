// IGridVisualizer.cs

using System.Collections.Generic;
using Project.Scripts.Room.Reworked;
using UnityEngine;

public interface IGridVisualizer
{
    void Initialize(ref Dictionary<Vector2Int, CellData> grid, float tileSize, Vector3 gridOrigin, MeshFilter meshFilter);
    void SetVisibility(bool isVisible);
    void UpdateGrid();
}