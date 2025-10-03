using Certificacion798AC.Core.Events;
using Certificacion798AC.Data;
using UnityEngine;
using VContainer.Unity;
using System.Collections.Generic;
using System.Linq;

namespace Certificacion798AC.Services.Interaction
{
    /// <summary>
    /// El intérprete. Escucha eventos genéricos de la Vista
    /// y los convierte en comandos específicos.
    /// </summary>
    public class InteractionSystem : IInteractionSystem, IInitializable
    {
        // --- DEPENDENCIAS --- //
        private readonly IEventBus _eventBus;
        private readonly Dictionary<string, SwitchConfigData> _switchConfigs;

        // --- CONSTRUCTOR --- //
        public InteractionSystem(IEventBus eventBus, List<SwitchConfigData> switchConfigs)
        {
            _eventBus = eventBus;

            _switchConfigs = switchConfigs.ToDictionary(config => config.InteractableID);
        }

        // --- LÓGICA DE INICIALIZACIÓN --- //
        public void Initialize()
        {
            // Se suscribe a cuando se detecta una interacción
            _eventBus.Subscribe<InteractableSelectedEvent>(OnInteractableSelected);

            // Se suscribe a la fase de cuando la interacción termina
            _eventBus.Subscribe<InteractableUnselectedEvent>(OnInteractableUnselected);
        }

        // --- MANEJADOR DE EVENTOS --- //
        private void OnInteractableUnselected(InteractableUnselectedEvent e)
        {
            //Debug.LogError("HOLAAA");

            // Intentamos encontrar una configuración que coincida con el ID del evento
            if (_switchConfigs.TryGetValue(e.ID, out var config))
            {
                float angle = 0f;

                switch (config.AxisOfRotation)
                {
                    case SwitchConfigData.RotationAxis.X:
                        angle = e.SourceTransform.localEulerAngles.x;
                        break;
                    case SwitchConfigData.RotationAxis.Y:
                        angle = e.SourceTransform.localEulerAngles.y;
                        break;
                    case SwitchConfigData.RotationAxis.Z:
                        angle = e.SourceTransform.localEulerAngles.z;
                        break;
                }

                // Usamos un booleano "nulable" para representar los tres estados (ON, OFF, NINGUNO)
                bool? newState = null;

                //Debug.LogError("[InteractionSystem]: Angulo: " + angle);

                if (angle >= config.OffZoneStartAngle && angle <= config.OffZoneEndAngle)
                {
                    // El ángulo está en la zona OFF. El estado deseado es "Bloqueado".
                    newState = true;
                }
                else if (angle >= config.OnZoneStartAngle && angle <= config.OnZoneEndAngle)
                {
                    // El ángulo está en la zona ON. El estado deseado es "Disponible".
                    newState = false;
                }

                // Si 'newState' sigue siendo null, significa que cayó en la zona muerta.

                // Si se ha determinado un nuevo estado (no está en la zona muerta)...
                if (newState.HasValue)
                {
                    // Publicamos el comando
                    var command = new SetLockStateCommand(config.AssociatedLockType, newState.Value);

                    _eventBus.Publish(command);
                }
                // Si está en la zona muerta, simplemente no hacemos nada.
            }
            // En el futuro, podríamos tener:
            // else if (e.ID == "EngineLockSwitch_Handle") { ... }
        }


        private void OnInteractableSelected(InteractableSelectedEvent e)
        {
            // Usamos un 'switch' statement para que sea más limpio y escalable
            // que un 'if/else if'.
            switch (e.ID)
            {
                case "CabinEntryButton":
                    // Publica el comando para confinar al jugador.
                    _eventBus.Publish(new SetPlayerLocationStateCommand(PlayerLocationState.InCabin));
                    break;

                case "CabinExitButton":
                    // NUEVO: Publica el comando para liberar al jugador.
                    _eventBus.Publish(new SetPlayerLocationStateCommand(PlayerLocationState.FreeRoam));
                    break;

                    // En el futuro, podríamos tener más casos aquí.
            }
        }
    }
}