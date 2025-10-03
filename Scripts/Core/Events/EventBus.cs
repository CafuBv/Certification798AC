using System;
using System.Collections.Generic;

namespace Certificacion798AC.Core.Events
{
    /// <summary>
    /// "Estación de radio" que cumple las reglas de IEventBus.
    /// Funciona guardando una lista de todos los oyentes para cada tipo de mensaje.
    /// </summary>
    public class EventBus : IEventBus
    {
        //--- ESTADO INTERNO ---//

        // Lista de todos los oyentes para cada tipo de mensaje
        // Guardamos 'Delegate' porque es un tipo base para cualquier función ('Action').
        // Basicamente este diccionario nos sirve para encontrar como una lista de todos los delegados ('El delegado puede ser una función o puede contener varias de funciones de un tipo flexible') en función de un tipo (evento o situación)
        private readonly Dictionary<Type, List<Delegate>> _listeners = new Dictionary<Type, List<Delegate>>();


        //--- MÉTODOS PÚBLICOS (API) ---//

        /// <summary>
        /// Sintoniza una "frecuencia" (un tipo de evento).
        /// </summary>
        public void Subscribe<T>(Action<T> listener)
        {
            // Obtener el tipo del mensaje que se quiere escuchar
            // Si T es 'FallaDeMotor', eventType será 'FallaDeMotor'.
            Type eventType = typeof(T);

            // Revisamos a todos nuestros oyentes ¿Tenemos alguna lista para ese tipo de evento?
            if (!_listeners.ContainsKey(eventType))
            {
                // Si no, creamos una nueva lista para guardar las funciones que se activaran al ejecutar dicho tipo
                _listeners[eventType] = new List<Delegate>();
            }

            // Se añade la función específica pasada por parámetros a la lista de 'listeners'
            _listeners[eventType].Add(listener);
        }

        /// <summary>
        /// Deja de escuchar una "frecuencia".
        /// </summary>
        public void Unsubscribe<T>(Action<T> listener)
        {
            Type eventType = typeof(T);
            if (_listeners.ContainsKey(eventType))
            {
                _listeners[eventType].Remove(listener);
            }
        }

        /// <summary>
        /// Emite un mensaje en una "frecuencia".
        /// </summary>
        public void Publish<T>(T eventToPublish)
        {
            Type eventType = typeof(T);
            if (_listeners.ContainsKey(eventType))
            {
                // Hacemos una copia para evitar problemas si alguien se desuscribe mientras publicamos
                // Habría problemas si se modifica la lista mientras la estamos recorriendo para ejecutar la "publicación"
                foreach (var listener in new List<Delegate>(_listeners[eventType]))
                {
                    // Invocamos la función de cada oyente, pasándole el mensaje.
                    // El "as Action<T>" es para asegurarnos de que tratamos al delegado
                    // como el tipo de función correcto. 
                    (listener as Action<T>)?.Invoke(eventToPublish);
                }
            }
        }
    }
}