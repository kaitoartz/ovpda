using UnityEngine;
using UnityEngine.Animations;
using FS_CombatSystem;
using PaulosMenuController;

namespace MaykerStudio.Demo
{
    public class CameraOrbit : MonoBehaviour
    {
        [Header("Settings")]
        public float rotationSpeed = 5f;
        public float verticalAngleMin = -80f;
        public float verticalAngleMax = 80f;

        [Header("References")]
        [Tooltip("Arrastra aquí el GameObject del Jugador (que tiene el CombatController)")]
        public CombatController combatController;

        [Tooltip("El componente LookAtConstraint en este GameObject")]
        public LookAtConstraint lookAtConstraint; 
        
        private Vector2 _currentRotation;
        private bool _isMouseRotationEnabled;
        private Transform _currentTarget;

        public void Start()
        {
            _currentRotation = transform.eulerAngles;
            if (lookAtConstraint == null) {
                Debug.LogError("LookAtConstraint no está asignado en CameraOrbit.", this);
            }
            if (combatController == null) {
                Debug.LogError("CombatController no está asignado en CameraOrbit.", this);
            }
        }

        void Update()
        {
            // Solo procesa la rotación del mouse si está habilitada
            if (_isMouseRotationEnabled)
            {
                HandleRotation();
            }
        }


        void LateUpdate()
        {
            if (combatController == null || lookAtConstraint == null) return;

            if (GameMenuController.isGamePaused)
            {
                return;
            }

            if (combatController.CombatMode)
            {
                // MODO COMBATE (Lock-On)
                _isMouseRotationEnabled = false;
                Cursor.lockState = CursorLockMode.None; // Libera el cursor
                
                // Revisa si el objetivo del enemigo cambió
                Transform newTarget = combatController.TargetEnemy?.transform;
                if (newTarget != null && _currentTarget != newTarget)
                {
                    _currentTarget = newTarget;

                    // Limpia la lista de sources por si había uno viejo
                    while (lookAtConstraint.sourceCount > 0)
                    {
                        lookAtConstraint.RemoveSource(0);
                    }

                    // Asigna el nuevo enemigo
                    var source = new ConstraintSource { sourceTransform = _currentTarget, weight = 1.0f };
                    lookAtConstraint.AddSource(source);
                }
                
                // Activa el constraint
                lookAtConstraint.constraintActive = true;
                lookAtConstraint.weight = 1;
            }
            else
            {
                _isMouseRotationEnabled = true;
                Cursor.lockState = CursorLockMode.Locked;

                lookAtConstraint.constraintActive = false;
                lookAtConstraint.weight = 0;
                _currentTarget = null;
            }
        }

        void HandleRotation()
        {
            // Tu lógica de rotación del mouse (sin cambios)
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;
            _currentRotation.x -= mouseY;
            _currentRotation.y += mouseX;
            _currentRotation.x = Mathf.Clamp(_currentRotation.x, verticalAngleMin, verticalAngleMax);
            transform.rotation = Quaternion.Euler(_currentRotation.x, _currentRotation.y, 0);
        }
    }
}