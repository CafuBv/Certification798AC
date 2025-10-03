using UnityEngine;
using VContainer.Unity;
using Certificacion798AC.Core.Events;

namespace Certificacion798AC.Services.Debugging
{

    /// <summary>
    /// OYENTE DE PRUEBA.
    /// Su única responsabilidad es suscribirse a un evento específico
    /// y mostrar un mensaje en la consola cuando lo reciba.
    /// </summary>
    /// IInitializable es un contrato de VContainer que nos da un método 'Initialize'
    /// que se llama automáticamente después de que el objeto es creado y sus
    /// dependencias son inyectadas. Es como un "Start" para clases que no son MonoBehaviour.
    public class InteractionDebugLogger : IInitializable
    {
        // --- DEPENDENCIAS --- //

        // La "radio" de eventos de referencia
        private readonly IEventBus _eventBus;

        // --- CONSTRUCTOR --- //

        /// <summary>
        /// El constructor le dice a VContainer qué piezas necesita esta clase para ser construida.
        /// En este caso, solo pide una pieza: la que cumple el contrato IEventBus.
        /// </summary>
        public InteractionDebugLogger(IEventBus eventBus)
        {
            // VContainer nos la entrega, y la guardamos.
            _eventBus = eventBus;
        }


        // --- LÓGICA DE INICIALIZACIÓN --- //

        /// <summary>
        /// VContainer llama a este método automáticamente después de llamar al constructor.
        /// Es el lugar perfecto para sintonizar nuestra radio.
        /// </summary>
        public void Initialize()
        {
            // Le decimos a nuestra radio: "Quiero escuchar la frecuencia de los mensajes
            // del tipo 'InteractableUnselectedEvent'. Cuando recibas uno, llama a mi
            // función 'HandleInteractionEvent'".
            _eventBus.Subscribe<InteractableUnselectedEvent>(HandleInteractionEvent);
        }

        // --- MANEJADOR DE EVENTOS --- //

        /// <summary>
        /// Esta es la función que se ejecutará cada vez que recibamos el mensaje.
        /// </summary>
        /// <param name="e">El "sobre" (nuestro struct) que nos llega por la radio.</param>
        private void HandleInteractionEvent(InteractableUnselectedEvent e)
        {
            // Imprimimos un mensaje formateado en la consola, usando los datos del sobre.
            // La etiqueta '<color=...>' simplemente hace que el mensaje sea más visible.
            // Debug.LogError($"<color=#7CFC00>[InteractionDebugLogger]</color> Mensaje recibido! Objeto soltado con ID: <color=yellow>{e.ID}</color>. Su posición final es {e.SourceTransform.position}.");
        }
    }
}