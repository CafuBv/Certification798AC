using UnityEngine;
using VContainer;
using Certificacion798AC.Core.Events;

namespace Certificacion798AC.View.Audio
{

    [RequireComponent(typeof(AudioSource))]
    public class AudioPlayer : MonoBehaviour
    {
        // --- DEPENDENCIAS --- //
        private IEventBus _eventBus;


        // --- ESTADO INTERNO --- //
        private AudioSource _audioSource;


        [Inject]
        public void Construct(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            _eventBus.Subscribe<PlaySoundRequestEvent>(OnPlaySoundRequested);
        }
        private void OnDisable()
        {
            _eventBus.Unsubscribe<PlaySoundRequestEvent>(OnPlaySoundRequested);
        }

        private void OnPlaySoundRequested(PlaySoundRequestEvent e)
        {
            if (e.ClipToPlay != null)
            {
                _audioSource.PlayOneShot(e.ClipToPlay);
            }
        }
    }
}