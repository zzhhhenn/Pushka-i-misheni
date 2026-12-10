using UnityEngine;

namespace SimulationCourse
{
    // Обязательное условие чистого пролёта: контакт с перекладиной отменяет попытку.
    public sealed class DroneFrameContact : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision) { Report(collision, true); }
        private void OnCollisionStay(Collision collision) { Report(collision, true); }
        private void OnCollisionExit(Collision collision) { Report(collision, false); }
        private void Report(Collision collision, bool touching)
        {
            Gate gate = collision.collider.GetComponentInParent<Gate>();
            if (gate != null) gate.NotifyContact(collision.collider, touching);
        }
    }
}
