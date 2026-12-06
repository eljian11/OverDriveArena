using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Environment.Garage.Grid
{
    public interface IGridCreation
    {
        Dictionary<Vector2Int, CellData> CreateGrid();
    }
}