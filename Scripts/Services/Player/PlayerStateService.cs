using VContainer.Unity;
using Certificacion798AC.Core.Events;
using UnityEngine;

namespace Certificacion798AC.Services.Player
{
    public class PlayerStateService : IPlayerStateService, IInitializable
    {
        //  -- DEPENDENCIAS --
        private readonly IEventBus _eventBus;

        //  -- ESTADO INTERNO --
        public PlayerLocationState CurrentLocation { get; private set; } = PlayerLocationState.FreeRoam;

        public PlayerStateService(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void Initialize()
        {
            _eventBus.Subscribe<SetPlayerLocationStateCommand>(OnSetState);
        }

        private void OnSetState(SetPlayerLocationStateCommand command)
        {
            Debug.LogError("[PlayerStateService] Recibió la orden: " + command.TargetState);

            if (CurrentLocation == command.TargetState) return;

            CurrentLocation = command.TargetState;

            _eventBus.Publish(new PlayerLocationStateChangedEvent(CurrentLocation));
        }
    }
}