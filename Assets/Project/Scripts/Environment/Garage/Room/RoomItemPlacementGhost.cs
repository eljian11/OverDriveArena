using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Project.Scripts.Environment.Garage.Room
{
    [Serializable]
    public sealed class ItemPlacementGhost
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int SurfaceId = Shader.PropertyToID("_Surface");
        private static readonly int SrcBlendId = Shader.PropertyToID("_SrcBlend");
        private static readonly int DstBlendId = Shader.PropertyToID("_DstBlend");
        private static readonly int ZWriteId = Shader.PropertyToID("_ZWrite");

        private readonly List<Material> _ghostMaterials = new();

        [SerializeField] private Color _validColor = new(0.7f, 1f, 0.7f, 0.4f);
        [SerializeField] private Color _invalidColor = new(1f, 0.6f, 0.6f, 0.4f);

        public void Initialize(GameObject ghostPrefabInstance)
        {
            CleanupMaterials();

            if (ghostPrefabInstance == null) return;

            var renderers = ghostPrefabInstance.GetComponentsInChildren<Renderer>(true);
            
            foreach (var rend in renderers)
            {
                if (rend == null) continue;

                var materials = rend.materials;
                
                foreach (var mat in materials)
                {
                    if (mat == null) continue;

                    MakeTransparent(mat);
                    this._ghostMaterials.Add(mat);
                }
            }
        }

        public void UpdateGhostState(bool isLegalPlacement)
        {
            var targetColor = isLegalPlacement ? this._validColor : this._invalidColor;

            for (var i = 0; i < this._ghostMaterials.Count; i++)
            {
                var mat = this._ghostMaterials[i];
                if (mat == null) continue;

                if (mat.HasProperty(BaseColorId))
                    mat.SetColor(BaseColorId, targetColor);
                else if (mat.HasProperty(ColorId))
                    mat.SetColor(ColorId, targetColor);
            }
        }

        public void CleanupMaterials()
        {
            for (var i = 0; i < this._ghostMaterials.Count; i++)
            {
                if (this._ghostMaterials[i] != null)
                {
                    Object.Destroy(this._ghostMaterials[i]);
                }
            }

            this._ghostMaterials.Clear();
        }

        private static void MakeTransparent(Material mat)
        {
            if (!mat.HasProperty(SurfaceId)) return;

            mat.SetFloat(SurfaceId, 1f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.SetInt(SrcBlendId, (int)BlendMode.SrcAlpha);
            mat.SetInt(DstBlendId, (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt(ZWriteId, 0);
            mat.renderQueue = (int)RenderQueue.Transparent;
        }
    }
}