using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    [CreateAssetMenu(fileName = "NewItemData", menuName = "Room/Item Data")]
    public sealed class RoomItemData : ScriptableObject
    {
        public string itemId;
        public string itemName;
        public RoomItemCategory category = RoomItemCategory.Decor;
        public GameObject prefab;

        public Vector2Int Size => CalculateSize();

        private Vector2Int CalculateSize()
        {
            if (this.prefab == null)
            {
                return Vector2Int.one;
            }

            Transform target = this.prefab.transform.childCount > 0
                ? this.prefab.transform.GetChild(0)
                : this.prefab.transform;

            Vector3 scale = target.localScale;

            return new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(scale.x))),
                Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(scale.z)))
            );
        }
    }
}