using UnityEngine;
using VContainer;
using Certificacion798AC.Core.Events;
using System.Collections.Generic;

namespace TuProyecto.View.UI
{

    /// <summary>
    /// Script genérico que activa/desactiva GameObjects basándose
    /// en el estado de ubicación actual del jugador.
    /// </summary>
    public class StateDrivenVisibility : MonoBehaviour
    {
        // --- CONFIGURACIÓN (Inspector) --- //
        [Header("Configuración de Visibilidad")]
        [Tooltip("¿En qué estado de ubicación del jugador deben ser visibles estos objetos?")]
        [SerializeField] private PlayerLocationState _visibleState;

        [Tooltip("La lista de GameObjects que este script controlará.")]
        [SerializeField] private List<GameObject> _controlledObjects;

        // --- DEPENDENCIAS --- //
        private IEventBus _eventBus;

        // --- INYECCIÓN Y CICLO DE VIDA --- //
        [Inject]
        public void Construct(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        private void OnEnable()
        {
            _eventBus.Subscribe<PlayerLocationStateChangedEvent>(OnLocationStateChanged);
        }
        private void OnDisable()
        {
            _eventBus.Unsubscribe<PlayerLocationStateChangedEvent>(OnLocationStateChanged);
        }

        // --- MANEJADOR DE EVENTOS --- //
        private void OnLocationStateChanged(PlayerLocationStateChangedEvent e)
        {
            // Comparamos el nuevo estado del jugador con el estado que nos interesa.
            bool shouldBeVisible = (e.NewState == _visibleState);

            // Recorremos todos los objetos que controlamos y ajustamos su visibilidad.
            foreach (var obj in _controlledObjects)
            {
                if (obj != null && obj.activeSelf != shouldBeVisible)
                {
                    obj.SetActive(shouldBeVisible);
                }
            }
        }
    }
}