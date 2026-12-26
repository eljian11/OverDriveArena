/*
 * RigSimulation
 * -------------
 * Purpose: Executes 360° top-down vehicle physics, acceleration, steering,
 *          and lateral drift grip using the rig's Rigidbody and RigContext stats.
 * Usage:   Driven by RigController.FixedUpdate(). Consumes a RigControlCommand
 *          each physics step without knowing where the input came from.
 */

using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Core;
using UnityEngine;

namespace Project.Scripts.Rigs.Simulation
{
    public sealed class RigSimulation
    {
        private readonly RigContext _context;

        private const float BaseGripFactor = 8f;
        private const float MinMass = 0.5f;

        public float NormalizedSpeed { get; private set; }
        public bool IsDrifting { get; private set; }

        public RigSimulation(RigContext context)
        {
            this._context = context;
        }

        public void SimulateFixed(RigControlCommand command, float fixedDeltaTime)
        {
            if (this._context == null || this._context.View == null || this._context.View.Rigidbody == null)
            {
                return;
            }

            Rigidbody rb = this._context.View.Rigidbody;
            RigStatBlock stats = this._context.CurrentStats;

            float maxSpeed = Mathf.Max(1f, stats.maxSpeed);
            float acceleration = Mathf.Max(0f, stats.acceleration);
            float handling = Mathf.Max(0.5f, stats.handling);
            float driftGrip = Mathf.Clamp(stats.driftGrip, 0.05f, 1f);
            float mass = Mathf.Max(MinMass, stats.mass);

            rb.mass = mass;

            Vector2 moveInput = Vector2.ClampMagnitude(command.moveDirection, 1f);
            bool hasInput = moveInput.sqrMagnitude > 0.001f;
            this.IsDrifting = command.isDrifting && hasInput;

            Vector3 forward = rb.transform.forward;
            Vector3 right = rb.transform.right;

            // 1. Apply thrust in desired input direction (360° orthographic feel)
            if (hasInput)
            {
                Vector3 targetDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
                rb.AddForce(targetDirection * (acceleration * moveInput.magnitude), ForceMode.Acceleration);

                // Smoothly rotate chassis toward movement direction
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
                float turnRate = handling * (this.IsDrifting ? 0.85f : 1f);
                Quaternion nextRotation = Quaternion.Slerp(rb.rotation, targetRotation, turnRate * fixedDeltaTime);
                rb.MoveRotation(nextRotation);
            }

            // 2. Apply lateral grip vs drift slip
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            float forwardSpeed = Vector3.Dot(horizontalVelocity, forward);
            float lateralSpeed = Vector3.Dot(horizontalVelocity, right);

            float gripMultiplier = this.IsDrifting ? driftGrip : 1f;
            float lateralDamping = Mathf.Clamp01(BaseGripFactor * gripMultiplier * fixedDeltaTime);
            lateralSpeed = Mathf.Lerp(lateralSpeed, 0f, lateralDamping);

            Vector3 adjustedVelocity = (forward * forwardSpeed) + (right * lateralSpeed);

            // 3. Clamp top speed (preserve vertical velocity)
            if (adjustedVelocity.magnitude > maxSpeed)
            {
                adjustedVelocity = adjustedVelocity.normalized * maxSpeed;
            }

            rb.linearVelocity = new Vector3(adjustedVelocity.x, rb.linearVelocity.y, adjustedVelocity.z);
            this.NormalizedSpeed = adjustedVelocity.magnitude / maxSpeed;
        }
    }
}