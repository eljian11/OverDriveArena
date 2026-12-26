/*
 * RootLifetimeScope
 * -----------------
 * Purpose: Persistent VContainer root scope living in BootScene.
 *          Registers core managers and assets so child scene scopes
 *          (like RoomLifetimeScope) can inject them directly.
 */

using Project.Scripts._Systems.Persistence;
using Project.Scripts.Character;
using Project.Scripts.Currency;
using Project.Scripts.Rigs.Core;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Project.Scripts._Systems.Initializer
{
    public sealed class RootLifetimeScope : LifetimeScope
    {
        [Header("Core Managers")]
        [SerializeField] private DataManager _dataManager;
        [SerializeField] private CurrencyManager _currencyManager;
        [SerializeField] private WellnessManager _wellnessManager;

        [Header("Static Catalogs")]
        [SerializeField] private RigCatalog _rigCatalog;

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this.gameObject);
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(this._dataManager);
            builder.RegisterComponent(this._currencyManager);
            builder.RegisterComponent(this._wellnessManager);
            builder.RegisterInstance(this._rigCatalog);
        }
    }
}