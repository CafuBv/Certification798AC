
namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// Define los diferentes tipos de sistemas de bloqueo que existen en el camión.
    /// Este enum se usará en toda la aplicación para identificar un sistema específico.
    /// </summary>
    public enum LockType
    {
        Battery,
        Engine,
        Machine
    }
}