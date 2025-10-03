using UnityEngine;
using Oculus.Interaction; // ¡Importante! Usamos los tipos de Meta
using VContainer; // Para la inyección
using Certificacion798AC.Core.Events; // Para nuestro bus y eventos

namespace Certificacion798AC.View.Interaction
{

    /// <summary>
    /// ESTE SCRIPT ES UN TRADUCTOR.
    /// Se coloca en un GameObject que tenga un componente 'Interactable' de Meta.
    /// Su única responsabilidad es escuchar los eventos de Meta y publicarlos
    /// en nuestro EventBus con nuestro formato de mensaje personalizado.
    /// Es la única pieza que "habla" ambos idiomas: Meta y el nuestro.
    /// </summary>
    public class MetaInteractionBridge : MonoBehaviour
    {
        // --- DEPENDENCIAS --- //

        // Una referencia a nuestra estación de radio.
        // Fíjate que no tiene valor inicial. VContainer se lo dará.
        private IEventBus _eventBus;

        // Una referencia al componente 'Interactable' de Meta que está en este mismo GameObject.
        private IInteractable _metaInteractable;

        public Transform handle;


        // --- CONFIGURACIÓN --- //
        [Tooltip("ID único para este objeto en nuestra arquitectura.")]
        [SerializeField] private string _interactableID;


        /// <summary>
        /// Este es el método mágico de VContainer. Se llama "Inyección por Método".
        /// VContainer buscará este método con el atributo [Inject] y lo llamará
        /// automáticamente después de crear este objeto, pasándole las dependencias que pide.
        /// </summary>
        /// <param name="eventBus">VContainer busca en su "manual" cómo construir un IEventBus y nos lo entrega aquí.</param>
        [Inject]
        public void Construct(IEventBus eventBus)
        {
            _eventBus = eventBus;
            //Debug.LogError(_eventBus);
        }

        private void Awake()
        {
           
            //  Segun la estructura propuesta por Cafu (para los HandInteractables y PokeInteractables), 
            //  la idea es tener una jerarquía así:
            //  Padre->((Handle->Visuals) - SDKInteraction) por lo cual ahora la búsqueda 
            //  será del modo que handle tenga el script y por ello la busqueda se hace de la siguiente manera:
            _metaInteractable = transform.GetChild(1).gameObject.GetComponent<IInteractable>();

            handle = transform.GetChild(0);

        }

        private void OnEnable()
        {
            // La sintaxis "+=" significa "añadir mi función 'HandleStateChanged' a la lista de oyentes
            // del evento 'WhenStateChanged' de Meta".
            _metaInteractable.WhenStateChanged += HandleStateChanged;
        }
        private void OnDisable()
        {
            // La sintaxis "-=" significa "quitar mi función de la lista de oyentes".
            if (_metaInteractable != null) // Pequeño chequeo de seguridad
            {
                _metaInteractable.WhenStateChanged -= HandleStateChanged;
            }
        }

        /// <summary>
        /// Esta es la función que se ejecuta cada vez que el 'Interactable' de Meta cambia de estado (Normal -> Hover -> Select).
        /// </summary>
        /// <param name="args">El paquete de datos que nos envía Meta con información sobre el cambio de estado.</param>
        private void HandleStateChanged(InteractableStateChangeArgs args)
        {

            //  Comprobación de cuando el usuario interactue con algo
            if (args.NewState == InteractableState.Select)
            {
                //Debug.LogError($"[MetaInteractionBridge] El objeto '{_interactableID}' fue SELECCIONADO. Publicando evento.");

                _eventBus.Publish(new InteractableSelectedEvent(_interactableID, transform));
            }

            //  Para verificar cuando el usuario ha soltado algo, tomamos con referencia la documentación
            //  de meta para realizar la siguiente comprobación
            if (args.NewState == InteractableState.Normal && args.PreviousState == InteractableState.Hover)
            {
                //Debug.LogError($"[MetaInteractionBridge] El objeto '{_interactableID}' fue soltado. Publicando evento.");

                // Creamos nuestro "sobre" personalizado (nuestro struct).
                var eventData = new InteractableUnselectedEvent(_interactableID, handle);

                // Y lo echamos al buzón (publicamos en nuestro EventBus).
                _eventBus.Publish(eventData);
            }

        }
    }
}