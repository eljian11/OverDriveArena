using R3;
using UnityEngine;

namespace Project.Scripts.Character
{
    public sealed class WellnessManager : MonoBehaviour
    {
        private readonly IWellnessSystem _actorWellness = new ActorWellness();

        private readonly ReactiveProperty<float> _mentalHealth = new(ActorWellness.MaxMentalHealth);
        private readonly ReactiveProperty<float> _physicalHealth = new(ActorWellness.MaxPhysicalHealth);
        private readonly ReactiveProperty<WellnessState> _wellnessState = new();

        public ReadOnlyReactiveProperty<float> MentalHealth => this._mentalHealth;
        public ReadOnlyReactiveProperty<float> PhysicalHealth => this._physicalHealth;
        public ReadOnlyReactiveProperty<WellnessState> WellnessState => this._wellnessState;

        private void Awake()
        {
            SyncReactiveState();
        }

        private void OnDestroy()
        {
            this._mentalHealth.Dispose();
            this._physicalHealth.Dispose();
            this._wellnessState.Dispose();
        }

        public void UpdateWellnessValue(float mentalChange, float physicalChange)
        {
            this._actorWellness.UpdateWellnessValue(mentalChange, physicalChange);
            SyncReactiveState();
        }

        public void DebugUpdateMentalHealth(float mentalChange)
        {
            UpdateWellnessValue(mentalChange, 0f);
        }

        public void DebugUpdatePhysicalHealth(float physicalChange)
        {
            UpdateWellnessValue(0f, physicalChange);
        }

        public float GetMentalHealth() => this._mentalHealth.Value;
        public float GetPhysicalHealth() => this._physicalHealth.Value;
        public WellnessState GetWellnessState() => this._wellnessState.Value;

        private void SyncReactiveState()
        {
            this._mentalHealth.Value = this._actorWellness.GetMentalHealth();
            this._physicalHealth.Value = this._actorWellness.GetPhysicalHealth();
            this._wellnessState.Value = this._actorWellness.WellnessState;
        }
    }
}