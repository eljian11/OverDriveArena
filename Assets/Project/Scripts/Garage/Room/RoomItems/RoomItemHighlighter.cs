using UnityEngine;

namespace Project.Scripts.Garage.Room.RoomItems
{
    public sealed class RoomItemHighlighter : MonoBehaviour
    {
        [SerializeField] private Material _outlineMaterial;

        private Renderer[] _renderers;
        private Material[][] _originalMaterials;
        private Material[][] _outlinedMaterials;
        private bool _isHighlighted;

        private void Awake()
        {
            this._renderers = GetComponentsInChildren<Renderer>(true);
            this._originalMaterials = new Material[this._renderers.Length][];
            this._outlinedMaterials = new Material[this._renderers.Length][];

            for (int i = 0; i < this._renderers.Length; i++)
            {
                var rend = this._renderers[i];
                if (rend == null) continue;

                Material[] baseMats = rend.sharedMaterials;
                this._originalMaterials[i] = baseMats;

                if (this._outlineMaterial != null)
                {
                    Material[] expanded = new Material[baseMats.Length + 1];
                    for (int m = 0; m < baseMats.Length; m++)
                    {
                        expanded[m] = baseMats[m];
                    }
                    expanded[baseMats.Length] = this._outlineMaterial;
                    this._outlinedMaterials[i] = expanded;
                }
            }
        }

        public void SetHighlighted(bool active)
        {
            if (this._isHighlighted == active || this._outlineMaterial == null)
                return;

            this._isHighlighted = active;

            for (int i = 0; i < this._renderers.Length; i++)
            {
                var rend = this._renderers[i];
                if (rend == null) continue;

                rend.sharedMaterials = active
                    ? this._outlinedMaterials[i]
                    : this._originalMaterials[i];
            }
        }
    }
}