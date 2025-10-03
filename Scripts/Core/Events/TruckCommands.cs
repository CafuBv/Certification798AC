namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// Petición para cambiar el estado de un sistema de bloqueo específico.
    /// </summary>
    public readonly struct SetLockStateCommand
    {
        public readonly LockType Type;
        public readonly bool IsLocked;
        public SetLockStateCommand(LockType type, bool isLocked)
        {
            Type = type;
            IsLocked = isLocked;
        }
    }
}