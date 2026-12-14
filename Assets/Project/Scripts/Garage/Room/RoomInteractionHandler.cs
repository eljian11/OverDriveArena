using Project.Scripts.Garage.Room.RoomItems;
using UnityEngine;
using VContainer;

namespace Project.Scripts.Garage.Room
{
    public sealed class RoomInteractionHandler : MonoBehaviour
    {
        [SerializeField] private LayerMask _interactableLayer;
        [SerializeField] private float _maxRayDistance = 100f;

        private IRoomController _roomController;
        private Camera _mainCamera;
        private RoomItemView _hoveredItem;
        private RoomItemHighlighter _hoveredHighlighter;

        [Inject]
        public void Construct(IRoomController roomController)
        {
            this._roomController = roomController;
        }

        private void Awake()
        {
            this._mainCamera = Camera.main;
        }

        private void Update()
        {
            if (this._roomController != null && this._roomController.IsPlacing)
            {
                ClearHover();
                return;
            }

            UpdateHover();

            if (this._hoveredItem != null && Input.GetMouseButtonDown(0))
            {
                this._hoveredItem.TryInteract();
            }
        }

        private void UpdateHover()
        {
            var ray = this._mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, this._maxRayDistance, this._interactableLayer))
            {
                var itemView = hit.collider.GetComponentInParent<RoomItemView>();

                if (itemView != null)
                {
                    if (itemView != this._hoveredItem)
                    {
                        ClearHover();
                        this._hoveredItem = itemView;
                        this._hoveredHighlighter = itemView.GetComponent<RoomItemHighlighter>();
                        if (this._hoveredHighlighter != null)
                        {
                            this._hoveredHighlighter.SetHighlighted(true);
                        }
                    }

                    return;
                }
            }

            ClearHover();
        }

        private void ClearHover()
        {
            if (this._hoveredHighlighter != null)
            {
                this._hoveredHighlighter.SetHighlighted(false);
                this._hoveredHighlighter = null;
            }

            this._hoveredItem = null;
        }
    }
}