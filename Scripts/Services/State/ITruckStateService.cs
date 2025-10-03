namespace Certificacion798AC.Services.State
{
    using System;

    /// <summary>
    /// Define las reglas para el servicio que mantiene el estado del camión.
    /// Expone el estado actual y eventos para notificar cuando cambia.
    /// </summary>
    public interface ITruckStateService
    {
        // Una propiedad de solo lectura para que otros puedan consultar el estado actual.
        bool IsBatteryLocked { get; }
        bool IsEngineLocked { get; }
        bool IsMachineLocked { get; }
    }
}