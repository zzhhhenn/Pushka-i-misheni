using UnityEngine;

namespace SimulationCourse
{
    public sealed class DroneFollowCamera : MonoBehaviour
    {
        public Transform Drone;
        private void LateUpdate()
        {
            if (Drone == null) return;
            Vector3 forward = Vector3.ProjectOnPlane(Drone.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            transform.position = Drone.position - forward * 6.5f + Vector3.up * 3f;
            transform.LookAt(Drone.position + forward * 3f + Vector3.up * 0.4f);
        }
    }
}
