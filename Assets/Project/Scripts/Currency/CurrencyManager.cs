using R3;
using UnityEngine;

namespace Project.Scripts.Currency
{
    public sealed class CurrencyManager : MonoBehaviour
    {
        private readonly ReactiveProperty<int> _currentCurrency = new(0);

        public ReadOnlyReactiveProperty<int> CurrentCurrency => this._currentCurrency;

        public void AddCurrency(int amount)
        {
            this._currentCurrency.Value += amount;
            SaveCurrency();
        }

        public void DeductCurrency(int amount)
        {
            this._currentCurrency.Value -= amount;
            SaveCurrency();
        }

        private void SaveCurrency()
        {
            PlayerPrefs.SetInt("Currency", this._currentCurrency.Value);
        }

        private void LoadCurrency()
        {
            this._currentCurrency.Value = PlayerPrefs.GetInt("Currency", 0);
        }

        private void OnDestroy()
        {
            this._currentCurrency.Dispose();
        }
    }
}