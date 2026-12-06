using System.Collections.Generic;
using Project.Scripts.Environment.Garage;
using UnityEngine;

namespace Project.Scripts.Garage.Grid.Empty_Implementation
{
    public sealed class EmptyGridCreation : IGridCreation
    {
        public Dictionary<Vector2Int, CellData> CreateGrid()
        {
            return new Dictionary<Vector2Int, CellData>();
        }
    }
}