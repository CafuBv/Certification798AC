using System;

namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// Define el contrato para un sistema de comunicación centralizado (Bus de Eventos).
    /// Permite que diferentes partes del sistema se comuniquen sin conocerse directamente.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// Regla #1: Debe permitir que alguien "sintonice" un canal para escuchar mensajes.
        /// Quien se suscribe, debe proveer una "función de respuesta" (el 'listener')
        /// que se activará cuando llegue un mensaje del tipo 'T'.
        /// </summary>
        /// <typeparam name="T">El tipo de mensaje que se quiere escuchar.</typeparam>
        /// <param name="listener">La función que se ejecutará al recibir el mensaje.</param>
        void Subscribe<T>(Action<T> listener);

        /// <summary>
        /// Regla #2: Debe permitir que alguien "deje de escuchar" un canal.
        /// Esto es crucial para evitar problemas de memoria.
        /// </summary>
        void Unsubscribe<T>(Action<T> listener);

        /// <summary>
        /// Regla #3: Debe permitir que alguien "envíe" un mensaje a todos los que estén escuchando.
        /// </summary>
        /// <typeparam name="T">El tipo de mensaje que se va a enviar.</typeparam>
        /// <param name="eventToPublish">El objeto-mensaje que se envía.</param>
        void Publish<T>(T eventToPublish);
    }
}
