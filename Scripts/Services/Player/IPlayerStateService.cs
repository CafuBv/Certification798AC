using Certificacion798AC.Core.Events;

namespace Certificacion798AC.Services.Player
{
    public interface IPlayerStateService
    {
        PlayerLocationState CurrentLocation { get; }
    }
}