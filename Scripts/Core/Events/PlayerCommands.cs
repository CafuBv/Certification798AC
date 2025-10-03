// Archivo: PlayerCommands.cs
namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// Petición para cambiar la ubicación/estado del jugador.
    /// </summary>
    public readonly struct SetPlayerLocationStateCommand
    {
        public readonly PlayerLocationState TargetState;
        public SetPlayerLocationStateCommand(PlayerLocationState state)
        {
            TargetState = state;
        }
    }
}