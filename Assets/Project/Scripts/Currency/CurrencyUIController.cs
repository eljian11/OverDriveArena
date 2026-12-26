using R3;
using UnityEngine;
using VContainer;

namespace Project.Scripts.Currency
{
    public sealed class CurrencyUIController : MonoBehaviour
    {
        [SerializeField] private TextMesh _currencyText;

        private readonly CompositeDisposable _disposables = new();
        private CurrencyManager _currencyManager;

        [Inject]
        public void Construct(CurrencyManager currencyManager)
        {
            this._currencyManager = currencyManager;
        }

        private void Start()
        {
            this._currencyManager.CurrentCurrency
                .Subscribe(value => this._currencyText.text = value.ToString())
                .AddTo(this._disposables);
        }

        private void OnDestroy()
        {
            this._disposables.Dispose();
        }
    }
}