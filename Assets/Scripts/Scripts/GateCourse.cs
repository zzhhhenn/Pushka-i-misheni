using UnityEngine;

namespace SimulationCourse
{
    // Основа GateCourse из задания: свой Rigidbody, порядок рамок, направление.
    public sealed class GateCourse : MonoBehaviour
    {
        [SerializeField] private Rigidbody _vehicle;
        [SerializeField] private Gate[] _gates;
        public Rigidbody Vehicle => _vehicle;
        public Gate[] Gates => _gates;
        public int Passed { get; private set; }
        public int Total => _gates.Length;
        public bool Finished => Total > 0 && Passed >= Total;
        public string LastMessage { get; private set; } = "Пройдите жёлтую рамку по направлению стрелок";

        private void Awake()
        {
            for (int i = 0; i < _gates.Length; i++) _gates[i].Bind(this, i);
        }

        public void OnGateEntered(Gate gate, Rigidbody body)
        {
            if (body != _vehicle || Finished || gate.Index != Passed) return;
            if (Vector3.Dot(body.linearVelocity, gate.transform.forward) <= 0f) return;
            Passed++;
            LastMessage = Finished ? "Готово! Все рамки пройдены чисто." : "Чистый пролёт. Следующая рамка: " + (Passed + 1);
        }

        public void ReportTouch(Gate gate)
        {
            if (gate.Index == Passed && !Finished)
                LastMessage = "Касание рамки! Вернитесь перед ней и повторите пролёт.";
        }

        public void ResetCourse()
        {
            Passed = 0;
            LastMessage = "Пройдите жёлтую рамку по направлению стрелок";
            foreach (Gate gate in _gates) gate.ResetAttempt();
        }
    }
}
