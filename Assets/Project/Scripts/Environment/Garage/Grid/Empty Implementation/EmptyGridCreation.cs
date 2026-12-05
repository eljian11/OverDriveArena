using System.Collections.Generic;
using Project.Scripts.Environment.Reworked.Grid;
using Project.Scripts.Room.Reworked;
using UnityEngine;

namespace Project.Scripts.Environment.Garage.Grid.Empty_Implementation
{
    public sealed class EmptyGridCreation : IGridCreation
    {
        public Dictionary<Vector2Int, CellData> CreateGrid()
        {
            return new Dictionary<Vector2Int, CellData>();
        }
    }
}