using Certificacion798AC.Core.Events;
using UnityEngine;
using VContainer;

namespace TuProyecto.View.Visuals
{

    [RequireComponent(typeof(Renderer))]
    public class IndicatorLight : MonoBehaviour
    {
        // --- CONFIGURACIÓN (Inspector) --- //
        [Header("Configuración del Oyente")]
        [Tooltip("Elige qué tipo de bloqueo debe controlar esta luz.")]
        [SerializeField] private LockType _monitoredLockType;

        [Header("Configuración de Color")]
        // Si el switch está prendido quiere decir que está efectuando su funciójn de bloqueo por lo cuál está apagado como representando que el camión no se puede prender o como si estuviera apagado
        [SerializeField] private Color _onColor = Color.red;
        [SerializeField] private Color _offColor = Color.green;


        // --- DEPENDENCIAS --- //
        private IEventBus _eventBus;


        // --- REFERENCIAS INTERNAS --- //
        private Renderer _renderer;
        private Material _materialInstance;


        // --- INYECCIÓN Y CICLO DE VIDA --- //
        [Inject]
        public void Construct(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            // Creamos una instancia del material para no cambiar el asset original.
            _materialInstance = _renderer.material;

            UpdateVisuals(false);
        }

        private void OnEnable()
        {
            _eventBus.Subscribe<LockStateChangedEvent>(OnStateChanged);
        }

        private void OnDisable()
        {
            _eventBus.Unsubscribe<LockStateChangedEvent>(OnStateChanged);
        }


        // --- LÓGICA VISUAL --- //
        private void OnStateChanged(LockStateChangedEvent e)
        {
            if (e.Type != _monitoredLockType) return;

            UpdateVisuals(e.IsLocked);
        }

        private void UpdateVisuals(bool isLocked)
        {
            // La única misión de este método: cambiar el color basado en la "verdad" que recibe.
            _materialInstance.color = isLocked ? _offColor : _onColor;
        }
    }
}