
namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// Notificación de que la ubicación/estado del jugador HA CAMBIADO.
    /// </summary>
    public readonly struct PlayerLocationStateChangedEvent
    {
        public readonly PlayerLocationState NewState;
        public PlayerLocationStateChangedEvent(PlayerLocationState state)
        {
            NewState = state;
        }
    }
}