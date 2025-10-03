using VContainer.Unity;
using Certificacion798AC.Core.Events;
using Certificacion798AC.Data;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Certificacion798AC.Services.Audio
{

    /// <summary>
    /// Servicio de lógica que decide qué sonido debe reproducirse en respuesta a eventos del juego.
    /// </summary>
    public class SoundService : IInitializable
    {
        // --- DEPENDENCIAS --- //
        private readonly IEventBus _eventBus;
        // Un diccionario para buscar sonidos rápidamente, creado a partir de la SoundLibrary.
        private readonly Dictionary<LockType, AudioClip> _lockSoundMap;


        // --- CONSTRUCTOR (para la Inyección) --- //
        public SoundService(IEventBus eventBus, SoundLibrary soundLibrary)
        {
            _eventBus = eventBus;

            // Convertimos la lista de la biblioteca en un diccionario para búsquedas instantáneas.
            _lockSoundMap = soundLibrary.LockSounds.ToDictionary(map => map.LockType, map => map.SoundClip);
        }


        // --- INICIALIZACIÓN --- //
        public void Initialize()
        {
            // Se suscribe al evento de cambio de estado de los bloqueos.
            _eventBus.Subscribe<LockStateChangedEvent>(OnLockStateChanged);
        }


        // --- MANEJADOR DE EVENTOS --- //
        private void OnLockStateChanged(LockStateChangedEvent e)
        {
            //Debug.LogError("[SOUND SERVICE]: Recibido");
            // Intentamos encontrar un sonido para el tipo de bloqueo que ha cambiado.
            if (_lockSoundMap.TryGetValue(e.Type, out AudioClip clipToPlay))
            {
                // Si lo encontramos, publicamos la petición para reproducirlo.
                _eventBus.Publish(new PlaySoundRequestEvent(clipToPlay));
            }
        }
    }
}