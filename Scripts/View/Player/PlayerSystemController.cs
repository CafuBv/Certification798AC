using UnityEngine;
using VContainer;
using Certificacion798AC.Core.Events;

namespace Certificacion798AC.View.Player
{

    /// <summary>
    /// Este script es el "Actuador" principal del jugador en la escena.
    /// Escucha los cambios de estado del jugador y manipula los componentes
    /// del GameObject del jugador (como su transform y su sistema de locomoción).
    /// </summary>
    public class PlayerSystemController : MonoBehaviour
    {
        // --- CONFIGURACIÓN (Inspector) --- //
        [Header("Referencias de Escena")]
        [Tooltip("El GameObject que representa a todo el 'rig' del jugador.")]
        [SerializeField] private Transform _playerRig;

        [Tooltip("El objeto del sistema de movimiento que se debe activar/desactivar")]
        [SerializeField] private GameObject _locomotionGO;

        [Tooltip("El punto de destino al que el jugador será transportado al entrar en la cabina.")]
        [SerializeField] private Transform _cabinDestination;
        [Tooltip("El punto de destino al que el jugador será transportado al salir de la cabina.")]
        [SerializeField] private Transform _cabinOutside;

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
            // Se suscribe al anuncio oficial del cambio de estado de ubicación del jugador.
            _eventBus.Subscribe<PlayerLocationStateChangedEvent>(OnLocationStateChanged);
        }

        private void OnDisable()
        {
            _eventBus.Unsubscribe<PlayerLocationStateChangedEvent>(OnLocationStateChanged);
        }

        // --- MANEJADOR DE EVENTOS --- //
        private void OnLocationStateChanged(PlayerLocationStateChangedEvent e)
        {
            // Usamos un 'switch' para decidir qué hacer para cada nuevo estado.
            switch (e.NewState)
            {
                case PlayerLocationState.FreeRoam:
                    // Si el nuevo estado es libre, habilitamos la locomoción.
                    SetLocomotion(true);

                    TeleportPlayer(_cabinOutside);
                    
                    break;

                case PlayerLocationState.InCabin:
                    // Si el nuevo estado es en la cabina...
                    // 1. Deshabilitamos la locomoción.
                    SetLocomotion(false);
                    // 2. Transportamos al jugador al destino.
                    TeleportPlayer(_cabinDestination);
                    // 3. (Opcional) Publicamos un evento para que suene un "clack" de puerta.
                    //_eventBus.Publish(new PlaySoundRequestEvent(/* Aquí iría un AudioClip de la SoundLibrary */));
                    break;
            }
        }

        // --- MÉTODOS DE ACCIÓN --- //
        private void SetLocomotion(bool isEnabled)
        {
            if (_locomotionGO != null)
            {
                _locomotionGO.SetActive(isEnabled);
            }
        }

        private void TeleportPlayer(Transform destination)
        {
            if (_playerRig != null && destination != null)
            {
                // Movemos y rotamos el rig del jugador para que coincida con el destino.
                _playerRig.position = destination.position;
                _playerRig.rotation = destination.rotation;

                //OVRManager.display.RecenterPose();
            }
        }
    }
}