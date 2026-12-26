/*
 * RigController
 * -------------
 * Purpose: Main runtime coordinator for an active rig.
 * Usage:   Binds RigView, RigContext, IRigControlSource, and RigSimulation.
 *          Samples input in Update(), ticks attached modules & engine visuals,
 *          and runs physics inside FixedUpdate().
 */

using System.Collections.Generic;
using Project.Scripts.Rigs.Chassis;
using Project.Scripts.Rigs.Controls.Interface;
using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Core.Interface;
using Project.Scripts.Rigs.Core.Model;
using Project.Scripts.Rigs.Modules.View;
using Project.Scripts.Rigs.Simulation;
using UnityEngine;

namespace Project.Scripts.Rigs.Core
{
    public sealed class RigController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RigView _rigView;
        [SerializeField] private MonoBehaviour _controlSourceComponent;

        private readonly RigContext _context = new();
        private readonly RigAssembler _assembler = new();
        private RigSimulation _simulation;
        private IRigControlSource _controlSource;
        private RigControlCommand _latestCommand;

        public RigContext Context => this._context;
        public RigView View => this._rigView;

        private void Awake()
        {
            if (this._rigView == null)
            {
                this._rigView = GetComponent<RigView>();
            }

            if (this._controlSourceComponent is IRigControlSource source)
            {
                this._controlSource = source;
            }

            this._simulation = new RigSimulation(this._context);
        }

        public void SetControlSource(IRigControlSource controlSource)
        {
            this._controlSource = controlSource;
        }

        public void AssembleRig(
            ChassisDefinition chassisDefinition,
            IReadOnlyDictionary<string, RigPartDefinition> socketLoadout)
        {
            this._assembler.Assemble(this._rigView, this._context, chassisDefinition, socketLoadout);
        }

        private void Update()
        {
            if (this._controlSource != null)
            {
                this._latestCommand = this._controlSource.SampleCommand();
            }
            else
            {
                this._latestCommand = RigControlCommand.Empty;
            }

            float dt = Time.deltaTime;
            IReadOnlyList<IRigModule> modules = this._context.Modules;

            for (int i = 0; i < modules.Count; i++)
            {
                IRigModule module = modules[i];
                if (module == null)
                {
                    continue;
                }

                module.Tick(dt);

                if (module is EngineModuleView engineView)
                {
                    engineView.UpdateThrottleVisuals(
                        this._simulation.NormalizedSpeed,
                        this._simulation.IsDrifting
                    );
                }
            }
        }

        private void FixedUpdate()
        {
            this._simulation?.SimulateFixed(this._latestCommand, Time.fixedDeltaTime);
        }
    }
}