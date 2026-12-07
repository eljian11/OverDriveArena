using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    [CreateAssetMenu(fileName = "NewItemData", menuName = "Room/Item Data")]
    public class RoomItemData : ScriptableObject
    {
        public string itemId;
        public string itemName;
        public RoomItemCategory category = RoomItemCategory.Decor;
        public Vector2Int Size => TranslateTransform(); 
        public GameObject prefab;

        private Vector2Int TranslateTransform()
        {
            if (this.prefab == null)
            {
                return new(1, 1);
            }

            Vector3 scale = this.prefab.transform.GetChild(0).localScale;
            
            return new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(scale.x))),
                Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(scale.z)))
            );
        }
    }
}