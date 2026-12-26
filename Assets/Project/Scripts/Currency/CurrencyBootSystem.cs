/*
 * CurrencyBootSystem
 * ------------------
 * Purpose: Boot adapter for CurrencyManager so currency loads during boot
 *          after PersistenceBootSystem is ready.
 */

using System.Threading;
using System.Threading.Tasks;
using Project.Scripts._Systems.Initializer;
using UnityEngine;

namespace Project.Scripts.Currency
{
    public sealed class CurrencyBootSystem : BootSystemBase
    {
        [SerializeField] private CurrencyManager _currencyManager;

        public override Task InitializeAsync(CancellationToken cancellationToken)
        {
            if (this._currencyManager == null)
            {
                this._currencyManager = GetComponent<CurrencyManager>();
            }

            return Task.CompletedTask;
        }
    }
}