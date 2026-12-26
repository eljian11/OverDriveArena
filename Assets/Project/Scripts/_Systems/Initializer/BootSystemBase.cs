/*
 * BootSystemBase
 * --------------
 * Purpose: Optional MonoBehaviour base class for inspector-pluggable boot systems.
 * Usage:   Inherit from this (or wrap an existing manager like DataManager,
 *          WellnessManager, or CurrencyManager) and drag it into Bootstrapper's
 *          list. Lower InitializationOrder runs first.
 */

using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Project.Scripts._Systems.Initializer
{
    public abstract class BootSystemBase : MonoBehaviour, IBootSystem
    {
        [Header("Boot Configuration")]
        [SerializeField] private int _initializationOrder = 0;

        public virtual string SystemName => this.GetType().Name;
        public int InitializationOrder => this._initializationOrder;

        public abstract Task InitializeAsync(CancellationToken cancellationToken);
    }
}