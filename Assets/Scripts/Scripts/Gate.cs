using System.Collections.Generic;
using UnityEngine;

namespace SimulationCourse
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class Gate : MonoBehaviour
    {
        [SerializeField] private Renderer[] _frame;
        private GateCourse _course;
        private bool _enteredForward;
        private bool _invalid;
        private readonly HashSet<Collider> _contacts = new HashSet<Collider>();
        public int Index { get; private set; }

        public void Bind(GateCourse course, int index)
        {
            _course = course;
            Index = index;
            GetComponent<BoxCollider>().isTrigger = true;
        }

        public void SetColor(Color color)
        {
            var properties = new MaterialPropertyBlock();
            properties.SetColor("_BaseColor", color);
            properties.SetColor("_Color", color);
            foreach (Renderer part in _frame) part.SetPropertyBlock(properties);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_course == null || other.attachedRigidbody != _course.Vehicle) return;
            Rigidbody body = other.attachedRigidbody;
            _enteredForward = transform.InverseTransformPoint(body.worldCenterOfMass).z < 0f
                && Vector3.Dot(body.linearVelocity, transform.forward) > 0f;
            _invalid = _contacts.Count > 0;
        }

        private void OnTriggerExit(Collider other)
        {
            if (_course == null || other.attachedRigidbody != _course.Vehicle) return;
            Rigidbody body = other.attachedRigidbody;
            // Зачёт только после полного выхода вперёд; касание в ходе попытки её отменяет.
            if (_enteredForward && !_invalid && transform.InverseTransformPoint(body.worldCenterOfMass).z > 0f)
                _course.OnGateEntered(this, body);
            _enteredForward = false;
        }

        public void NotifyContact(Collider bar, bool touching)
        {
            if (touching)
            {
                _contacts.Add(bar);
                _invalid = true;
                if (_course != null) _course.ReportTouch(this);
            }
            else _contacts.Remove(bar);
        }

        public void ResetAttempt()
        {
            _enteredForward = false;
            _invalid = false;
            _contacts.Clear();
        }
    }
}
