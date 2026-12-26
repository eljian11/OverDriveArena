/*
 * WellnessBootSystem
 * ------------------
 * Purpose: Boot adapter for WellnessManager so wellness state initializes
 *          during boot after PersistenceBootSystem is ready.
 */

using System.Threading;
using System.Threading.Tasks;
using Project.Scripts._Systems.Initializer;
using UnityEngine;

namespace Project.Scripts.Character
{
    public sealed class WellnessBootSystem : BootSystemBase
    {
        [SerializeField] private WellnessManager _wellnessManager;

        public override Task InitializeAsync(CancellationToken cancellationToken)
        {
            if (this._wellnessManager == null)
            {
                this._wellnessManager = GetComponent<WellnessManager>();
            }

            return Task.CompletedTask;
        }
    }
}