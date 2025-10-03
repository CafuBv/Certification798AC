namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// Notificación de que el estado de un sistema de bloqueo específico ha cambiado.
    /// </summary>
    public readonly struct LockStateChangedEvent
    {
        public readonly LockType Type;
        public readonly bool IsLocked;
        public LockStateChangedEvent(LockType type, bool isLocked)
        {
            Type = type;
            IsLocked = isLocked;
        }
    }
}
