using System;
using VContainer.Unity;
using Certificacion798AC.Core.Events;
using UnityEngine;

namespace Certificacion798AC.Services.State
{

    /// <summary>
    /// El cerebro del camión. Mantiene el estado y
    /// reacciona a los comandos para cambiarlo.
    /// </summary>
    public class TruckStateService : ITruckStateService, IInitializable
    {
        // --- DEPENDENCIAS --- //
        private readonly IEventBus _eventBus;


        // --- ESTADO INTERNO --- //
        private bool _isBatteryLocked = false; // Estado inicial por defecto
        private bool _isEngineLocked = false; // Estado inicial por defecto
        private bool _isMachineLocked = false; // Estado inicial por defecto


        // --- API PÚBLICA (del contrato ITruckStateService) --- //
        public bool IsBatteryLocked => _isBatteryLocked;
        public bool IsEngineLocked => _isEngineLocked;
        public bool IsMachineLocked => _isMachineLocked;


        // --- CONSTRUCTOR --- //
        public TruckStateService(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }


        // --- INICIALIZACIÓN --- //
        public void Initialize()
        {
            // Se suscribe a los comandos (por ahora solo está el comando de cuando se bloquea el interruptor de batería).
            _eventBus.Subscribe<SetLockStateCommand>(OnSetLockState);
        }


        // --- MANEJADOR DE COMANDOS --- //
        private void OnSetLockState(SetLockStateCommand command)
        {

            switch (command.Type)
            {
                case LockType.Battery:
                    //if (_isBatteryLocked == command.IsLocked) return;
                    _isBatteryLocked = command.IsLocked;
                    break;
                case LockType.Engine:
                    //if (_isEngineLocked == command.IsLocked) return;
                    _isEngineLocked = command.IsLocked;
                    break;
                case LockType.Machine:
                    //if (_isMachineLocked == command.IsLocked) return;
                    _isMachineLocked = command.IsLocked;
                    break;
            }

            _eventBus.Publish(new LockStateChangedEvent(command.Type, command.IsLocked));
        }
    }
}