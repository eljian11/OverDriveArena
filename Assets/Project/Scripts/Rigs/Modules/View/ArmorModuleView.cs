/*
 * ArmorModuleView
 * ---------------
 * Purpose: Visual view for armor plating modules.
 * Usage:   Manages armor plate renderers and triggers brief hit-flash feedback
 *          when the rig absorbs damage.
 */

using UnityEngine;

namespace Project.Scripts.Rigs.Modules.View
{
    public sealed class ArmorModuleView : RigModuleView
    {
        [Header("Hit Flash")]
        [SerializeField] private Renderer[] _plateRenderers;
        [SerializeField] private Color _hitFlashColor = Color.white;
        [SerializeField] private float _hitFlashDuration = 0.08f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock _propertyBlock;
        private float _flashTimer;

        private void Awake()
        {
            this._propertyBlock = new MaterialPropertyBlock();

            if (this._plateRenderers == null || this._plateRenderers.Length == 0)
            {
                this._plateRenderers = GetComponentsInChildren<Renderer>(true);
            }
        }

        public void TriggerHitFlash()
        {
            this._flashTimer = this._hitFlashDuration;
            ApplyFlashColor(this._hitFlashColor, true);
        }

        public override void Tick(float deltaTime)
        {
            if (this._flashTimer <= 0f)
            {
                return;
            }

            this._flashTimer -= deltaTime;
            if (this._flashTimer <= 0f)
            {
                ApplyFlashColor(Color.white, false);
            }
        }

        private void ApplyFlashColor(Color color, bool overrideColor)
        {
            if (this._plateRenderers == null)
            {
                return;
            }

            for (int i = 0; i < this._plateRenderers.Length; i++)
            {
                Renderer rend = this._plateRenderers[i];
                if (rend == null)
                {
                    continue;
                }

                if (overrideColor)
                {
                    this._propertyBlock.SetColor(BaseColorId, color);
                    rend.SetPropertyBlock(this._propertyBlock);
                }
                else
                {
                    rend.SetPropertyBlock(null);
                }
            }
        }
    }
}