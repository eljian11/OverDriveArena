/*
 * PlayerRigInputControl
 * ---------------------
 * Purpose: Player-driven implementation of IRigControlSource.
 * Usage:   Samples keyboard/editor input (and optional external joystick vector)
 *          into a RigControlCommand for RigController each frame.
 */

using Project.Scripts.Rigs.Controls.Interface;
using Project.Scripts.Rigs.Controls.Model;
using UnityEngine;

namespace Project.Scripts.Rigs.Controls.Implementation
{
    public sealed class PlayerRigInputControl : MonoBehaviour, IRigControlSource
    {
        [Header("Debug / Editor Keys")] [SerializeField]
        private KeyCode _driftKey = KeyCode.LeftShift;

        [SerializeField] private KeyCode _ultimateKey = KeyCode.Space;

        private Vector2 _externalMoveInput;
        private bool _externalDrift;
        private bool _externalFire;
        private bool _externalUltimate;

        public void SetExternalInput(Vector2 moveDirection, bool isDrifting, bool isFiring, bool triggerUltimate)
        {
            this._externalMoveInput = Vector2.ClampMagnitude(moveDirection, 1f);
            this._externalDrift = isDrifting;
            this._externalFire = isFiring;
            this._externalUltimate = triggerUltimate;
        }

        public RigControlCommand SampleCommand()
        {
            Vector2 move = this._externalMoveInput;

#if UNITY_EDITOR || UNITY_STANDALONE
            if (move.sqrMagnitude < 0.001f)
            {
                float x = Input.GetAxisRaw("Horizontal");
                float y = Input.GetAxisRaw("Vertical");
                move = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
            }
#endif

            return new RigControlCommand
            {
                moveDirection = move,
                isDrifting = this._externalDrift || Input.GetKey(this._driftKey),
                isFiring = this._externalFire || Input.GetMouseButton(0),
                triggerUltimate = this._externalUltimate || Input.GetKeyDown(this._ultimateKey)
            };
        }
    }
}