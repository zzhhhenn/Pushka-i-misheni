using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SimulationCourse
{
    // Собственная доработка: HUD, таймер, цвета рамок, переключатель и быстрый повтор.
    // Можно отключить весь компонент: учебная физика и чистые пролёты продолжат работать.
    public sealed class DronePracticeExtras : MonoBehaviour
    {
        public Rigidbody Drone;
        public DroneAutoLevel Stabilizer;
        public GateCourse Course;
        public int Stage;
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private float _elapsed;
        private bool _running;
        private int _lastPassed = -1;
        private GUIStyle _text;

        private void Awake()
        {
            _startPosition = Drone.position;
            _startRotation = Drone.rotation;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.rKey.wasPressedThisFrame) Restart();
                if (Stabilizer != null && keyboard.tabKey.wasPressedThisFrame) Stabilizer.enabled = !Stabilizer.enabled;
                if (keyboard.digit1Key.wasPressedThisFrame) OpenStage(0);
                if (keyboard.digit2Key.wasPressedThisFrame) OpenStage(1);
                if (keyboard.digit3Key.wasPressedThisFrame) OpenStage(2);
            }
            if (Course == null) return;
            if (Course.Passed != _lastPassed)
            {
                _running = Course.Passed > 0 && !Course.Finished;
                for (int i = 0; i < Course.Total; i++)
                    Course.Gates[i].SetColor(i < Course.Passed ? new Color(0.2f, 0.8f, 0.3f)
                        : i == Course.Passed ? new Color(1f, 0.8f, 0.1f) : new Color(0.75f, 0.78f, 0.82f));
                _lastPassed = Course.Passed;
            }
            if (_running) _elapsed += Time.deltaTime;
        }

        public void Restart()
        {
            Drone.position = _startPosition;
            Drone.rotation = _startRotation;
            Drone.linearVelocity = Vector3.zero;
            Drone.angularVelocity = Vector3.zero;
            Drone.WakeUp();
            Physics.SyncTransforms();
            if (Course != null) Course.ResetCourse();
            _elapsed = 0f;
            _running = false;
            _lastPassed = -1;
        }

        private void OpenStage(int stage)
        {
            string[] scenes = { "DroneManual", "DroneAutoLevel", "DroneCourse" };
            SceneManager.LoadScene(scenes[stage]);
        }

        private void OnGUI()
        {
            if (_text == null) _text = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            GUILayout.BeginArea(new Rect(12, 12, 345, 370), GUI.skin.box);
            GUILayout.Label(new[] { "1. Ручной дрон", "2. Стабилизация", "3. Дрон сквозь рамки" }[Stage], _text);
            GUILayout.Label("W/S — нос вниз/вверх; A/D — крен\nQ/E — поворот; Space / левый Ctrl — тяга", _text);
            GUILayout.Label("Высота: " + Drone.position.y.ToString("F2") + " м   Наклон: "
                + Vector3.Angle(Drone.transform.up, Vector3.up).ToString("F1") + "°", _text);
            GUILayout.Label("Скорость: " + Drone.linearVelocity.magnitude.ToString("F2") + " м/с", _text);
            if (Stabilizer != null)
            {
                bool enabledNow = GUILayout.Toggle(Stabilizer.enabled, "Стабилизатор (Tab)");
                if (enabledNow != Stabilizer.enabled) Stabilizer.enabled = enabledNow;
            }
            else GUILayout.Label("Стабилизатора нет — контрольная сцена", _text);
            if (Course != null)
            {
                GUILayout.Label("Рамки: " + Course.Passed + " / " + Course.Total + "   Время: " + _elapsed.ToString("F1") + " с", _text);
                GUILayout.Label(Course.LastMessage, _text);
            }
            else GUILayout.Label("Коротко наклоните корпус и отпустите клавишу.\nСравните поведение в сценах 1 и 2.", _text);
            if (GUILayout.Button("Вернуть на старт (R)")) Restart();
            GUILayout.Label("Переключение этапов: 1 / 2 / 3", _text);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("1. Ручной")) OpenStage(0);
            if (GUILayout.Button("2. Стабилизация")) OpenStage(1);
            if (GUILayout.Button("3. Рамки")) OpenStage(2);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }
    }
}
