using Certificacion798AC.Core.Events;
using Certificacion798AC.Data;
using UnityEngine;
using VContainer;

namespace TuProyecto.View.Visuals
{

    public class SnappingVisuals : MonoBehaviour
    {
        // --- CONFIGURACIÓN (Inspector) --- //
        [Header("Configuración del Oyente")]
        [Tooltip("Elige qué tipo de bloqueo al que está adjunto esta funcionalidad.")]
        [SerializeField] private LockType _monitoredLockType;

        [Header("Configuración del Snap")]
        [Tooltip("La 'ficha de datos' que contiene las rotaciones objetivo para este objeto.")]
        [SerializeField] private SwitchConfigData _config;
        [Tooltip("Qué tan rápido se realizará la animación de snap. Un valor más alto es más rápido.")]
        [SerializeField] private float _snapSpeed = 15f;
        [Tooltip("Si está activado, el interruptor se ajustará automáticamente a su posición final.")]
        [SerializeField] private bool _isSnappingEnabled = true;


        // --- DEPENDENCIAS --- //
        private IEventBus _eventBus;


        // --- ESTADO INTERNO --- //
        private Quaternion _targetRotation;
        private bool _isAnimating = false;


        // --- INYECCIÓN Y CICLO DE VIDA --- //
        [Inject]
        public void Construct(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        private void OnEnable()
        {
            // Se suscribe al anuncio oficial del bus.
            _eventBus.Subscribe<LockStateChangedEvent>(OnStateChanged);
            // Sincroniza posición inicial.
            InitializePosition(false);
        }

        private void OnDisable()
        {
            _eventBus.Unsubscribe<LockStateChangedEvent>(OnStateChanged);
        }

        /// <summary>
        /// El método Update se usa para realizar la animación suave del snap frame a frame.
        /// </summary>
        private void Update()
        {
            if (!_isSnappingEnabled || !_isAnimating) return;

            // Movemos la rotación actual un poco más cerca de la rotación objetivo.
            transform.localRotation = Quaternion.Lerp(transform.localRotation, _targetRotation, Time.deltaTime * _snapSpeed);

            // Si ya hemos llegado muy, muy cerca del objetivo, detenemos el snapping.
            // Quaternion.Angle es una forma fácil de medir la diferencia en grados.
            if (Quaternion.Angle(transform.localRotation, _targetRotation) < 0.1f)
            {
                transform.localRotation = _targetRotation; // Forzamos la posición final exacta.
                _isAnimating = false;
            }
        }

        // --- MANEJADOR DE EVENTOS --- //
        /// <summary>
        /// Esta es la función que se ejecuta cuando el estado lógico cambia.
        /// </summary>
        private void OnStateChanged(LockStateChangedEvent e)
        {

            if (e.Type != _monitoredLockType) return;

            if (!_isSnappingEnabled) return;

            //Debug.LogError("[SnappingVisuals]: Recibido evento de bloqueo, de tipo: " + e.IsLocked);

            // Leemos la rotación objetivo de nuestra "ficha de datos".
            _targetRotation = Quaternion.Euler(e.IsLocked ? _config.OffRotationEuler : _config.OnRotationEuler);

            _isAnimating = true;
        }

        // --- LÓGICA DE INICIALIZACIÓN --- //
        /// <summary>
        /// Establece la posición inicial del interruptor para que coincida con el estado lógico
        /// al inicio de la escena, sin animar.
        /// </summary>
        private void InitializePosition(bool isLocked)
        {
            _targetRotation = Quaternion.Euler(isLocked ? _config.OffRotationEuler : _config.OnRotationEuler);

            transform.localRotation = _targetRotation;

            _isAnimating = false;
        }
    }
}