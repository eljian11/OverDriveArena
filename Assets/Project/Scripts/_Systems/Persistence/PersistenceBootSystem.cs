/*
 * PersistenceBootSystem
 * ---------------------
 * Purpose: Boot adapter for DataManager so persistence initializes before
 *          dependent systems (Currency, Wellness, Garage, Rigs) load save data.
 */

using System.Threading;
using System.Threading.Tasks;
using Project.Scripts._Systems.Initializer;
using UnityEngine;

namespace Project.Scripts._Systems.Persistence
{
    public sealed class PersistenceBootSystem : BootSystemBase
    {
        [SerializeField] private DataManager _dataManager;

        public override Task InitializeAsync(CancellationToken cancellationToken)
        {
            if (this._dataManager == null)
            {
                this._dataManager = GetComponent<DataManager>();
            }

            return Task.CompletedTask;
        }
    }
}