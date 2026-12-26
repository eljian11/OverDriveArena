using System;
using R3;
using UnityEngine;
using VContainer;

namespace Project.Scripts.Character
{
    public sealed class WellnessUIController : MonoBehaviour
    {
        [SerializeField] private TextMesh _mentalHealthText;
        [SerializeField] private TextMesh _physicalHealthText;
        [SerializeField] private TextMesh _wellnessStateText;

        private readonly CompositeDisposable _disposables = new();

        private WellnessManager _wellnessManager;

        [Inject]
        public void Construct(WellnessManager wellnessManager)
        {
            this._wellnessManager = wellnessManager;
        }

        private void Start()
        {
            this._wellnessManager.MentalHealth
                .Subscribe(value => this._mentalHealthText.text = value.ToString())
                .AddTo(this._disposables);

            this._wellnessManager.PhysicalHealth
                .Subscribe(value => this._physicalHealthText.text = value.ToString())
                .AddTo(this._disposables);

            this._wellnessManager.WellnessState
                .Subscribe(state => this._wellnessStateText.text = state.ToString())
                .AddTo(this._disposables);
        }

        private void OnDestroy()
        {
            this._disposables.Dispose();
        }
    }
}