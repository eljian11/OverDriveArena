/*
 * RigBootSystem
 * -------------
 * Purpose: Boot adapter for the Rigs system. Validates the injected RigCatalog
 *          during boot before gameplay scenes load.
 */

using System.Threading;
using System.Threading.Tasks;
using Project.Scripts._Systems.Initializer;
using UnityEngine;
using VContainer;

namespace Project.Scripts.Rigs.Core
{
    public sealed class RigBootSystem : BootSystemBase
    {
        private RigCatalog _rigCatalog;

        public RigCatalog Catalog => this._rigCatalog;

        [Inject]
        public void Construct(RigCatalog rigCatalog)
        {
            this._rigCatalog = rigCatalog;
        }

        public override Task InitializeAsync(CancellationToken cancellationToken)
        {
            if (this._rigCatalog == null)
            {
                Debug.LogWarning("[RigBootSystem] RigCatalog was not injected.");
                return Task.CompletedTask;
            }

            Debug.Log(
                $"[RigBootSystem] Catalog ready ({this._rigCatalog.ChassisDefinitions.Count} chassis, " +
                $"{this._rigCatalog.PartDefinitions.Count} parts)."
            );

            return Task.CompletedTask;
        }
    }
}