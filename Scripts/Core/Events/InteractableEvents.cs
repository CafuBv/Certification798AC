using UnityEngine;

namespace Certificacion798AC.Core.Events
{
    // "Paquete de datos" que enviaremos cuando un interactuable es seleccionado (presionado, agarrado, etc)
    public readonly struct InteractableSelectedEvent
    {
        // --- CONTENIDO DEL PAQUETE --- //

        /// <summary>
        /// El identificador único del objeto que fue seleccionado
        /// </summary>
        public readonly string ID;

        /// <summary>
        /// Una referencia al Transform del objeto que fue seleccionado
        /// </summary>
        public readonly Transform SourceTransform;


        // --- CONSTRUCTOR --- //
        public InteractableSelectedEvent(string id, Transform sourceTransform)
        {
            ID = id;
            SourceTransform = sourceTransform;
        }
    }


    // "Paquete de datos" que enviaremos cuando un usuario termine de interactuar .
    // Es un struct para que sea ligero.
    public readonly struct InteractableUnselectedEvent
    {
        // --- CONTENIDO DEL PAQUETE --- //

        /// <summary>
        /// El identificador único del objeto que fue soltado.
        /// </summary>
        public readonly string ID;

        /// <summary>
        /// Una referencia al Transform del objeto que fue soltado.
        /// Esto es útil si necesitamos saber su posición o rotación final.
        /// </summary>
        public readonly Transform SourceTransform;

        // --- CONSTRUCTOR --- //

        /// <summary>
        /// Este es el método que usamos para crear un nuevo paquete,
        /// rellenando su contenido.
        /// </summary>
        public InteractableUnselectedEvent(string id, Transform sourceTransform)
        {
            ID = id;
            SourceTransform = sourceTransform;
        }
    }
}