/*
 * RigContext
 * ----------
 * Purpose: Shared runtime state container for an assembled rig.
 * Usage:   Implements IRigStatProvider so Simulation, UI, and Combat systems
 *          can read the combined RigStatBlock, active chassis, mounted modules,
 *          and physical RigView without holding direct references to each part.
 */

using System.Collections.Generic;
using Project.Scripts.Rigs.Chassis;
using Project.Scripts.Rigs.Chassis.View;
using Project.Scripts.Rigs.Controls.Model;
using Project.Scripts.Rigs.Core.Interface;

namespace Project.Scripts.Rigs.Core
{
    public sealed class RigContext : IRigStatProvider
    {
        private readonly List<IRigModule> _modules = new();
        private RigStatBlock _currentStats;

        public RigView View { get; private set; }
        public ChassisDefinition ChassisDefinition { get; private set; }
        public ChassisView ChassisView { get; private set; }
        public IReadOnlyList<IRigModule> Modules => this._modules;
        public RigStatBlock CurrentStats => this._currentStats;

        public void SetRigStructure(RigView view, ChassisDefinition chassisDefinition, ChassisView chassisView)
        {
            this.View = view;
            this.ChassisDefinition = chassisDefinition;
            this.ChassisView = chassisView;
            RecalculateStats();
        }

        public void RegisterModule(IRigModule module)
        {
            if (module == null || this._modules.Contains(module))
            {
                return;
            }

            this._modules.Add(module);
            RecalculateStats();
        }

        public void UnregisterModule(IRigModule module)
        {
            if (module == null)
            {
                return;
            }

            if (this._modules.Remove(module))
            {
                RecalculateStats();
            }
        }

        public void ClearModules()
        {
            this._modules.Clear();
            RecalculateStats();
        }

        public RigStatBlock RecalculateStats()
        {
            RigStatBlock total = this.ChassisDefinition != null
                ? this.ChassisDefinition.baseStats
                : RigStatBlock.Zero;

            for (int i = 0; i < this._modules.Count; i++)
            {
                IRigModule module = this._modules[i];
                if (module != null)
                {
                    total = RigStatBlock.Combine(total, module.GetStatContribution());
                }
            }

            this._currentStats = total;
            return this._currentStats;
        }
    }
}