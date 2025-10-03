using UnityEngine;
using Certificacion798AC.Core.Events;
using System.Collections.Generic;

namespace Certificacion798AC.Data
{
    // Clase especial de mapeo de sonidos para los switches de bloqueo
    [System.Serializable]
    public class SoundMapping
    {
        public LockType LockType;
        public AudioClip SoundClip;
    }

    /// <summary>
    /// Un ScriptableObject que actúa como una biblioteca de sonidos,
    /// asociando un tipo de evento (como un LockType) con un AudioClip.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundLibrary_Interaction", menuName = "Certifiction798AC/Data/Sound/Sound Library")]
    public class SoundLibrary : ScriptableObject
    {
        [Header("Mapeo de Sonidos de Bloqueo")]
        [Tooltip("Añade una entrada por cada tipo de bloqueo que deba tener un sonido.")]
        public List<SoundMapping> LockSounds;

        // En el futuro, podríamos añadir otras listas aquí, por ejemplo:
        // public List<ButtonSoundMapping> ButtonSounds;
    }
}