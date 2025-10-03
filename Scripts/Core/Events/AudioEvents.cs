using UnityEngine;

namespace Certificacion798AC.Core.Events
{

    /// <summary>
    /// Una petición para que un reproductor de audio en la escena
    /// reproduzca un AudioClip específico.
    /// </summary>
    public readonly struct PlaySoundRequestEvent
    {
        public readonly AudioClip ClipToPlay;
        public PlaySoundRequestEvent(AudioClip clip) { ClipToPlay = clip; }
    }
}