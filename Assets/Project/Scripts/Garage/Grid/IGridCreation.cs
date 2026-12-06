using System.Collections.Generic;
using UnityEngine;

namespace Project.Scripts.Garage.Grid
{
    public interface IGridCreation
    {
        Dictionary<Vector2Int, CellData> CreateGrid();
    }
}