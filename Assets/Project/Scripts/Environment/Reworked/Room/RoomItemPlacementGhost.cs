using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Project.Scripts.Environment.Reworked.Room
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
            _ghostMaterials.Clear();

            if (ghostPrefabInstance == null) return;

            var renderers = ghostPrefabInstance.GetComponentsInChildren<Renderer>(true);
            for (var r = 0; r < renderers.Length; r++)
            {
                var rend = renderers[r];
                if (rend == null) continue;

                var materials = rend.materials;
                for (var m = 0; m < materials.Length; m++)
                {
                    var mat = materials[m];
                    if (mat == null) continue;

                    MakeTransparent(mat);
                    _ghostMaterials.Add(mat);
                }
            }
        }

        public void UpdateGhostState(bool isLegalPlacement)
        {
            var targetColor = isLegalPlacement ? _validColor : _invalidColor;

            for (var i = 0; i < _ghostMaterials.Count; i++)
            {
                var mat = _ghostMaterials[i];
                if (mat == null) continue;

                if (mat.HasProperty(BaseColorId))
                    mat.SetColor(BaseColorId, targetColor);
                else if (mat.HasProperty(ColorId))
                    mat.SetColor(ColorId, targetColor);
            }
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