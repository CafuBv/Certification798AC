using Certificacion798AC.Core.Events;
using Certificacion798AC.Data;
using Certificacion798AC.Services.Debugging;
using Certificacion798AC.Services.Interaction;
using Certificacion798AC.Services.State;
using Certificacion798AC.Services.Audio;
using System.Linq;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Certificacion798AC.Services.Player;

namespace Certificacion798AC.Core.Architecture
{
    /// <summary>
    /// ESTE ES NUESTRO MANUAL DE INSTRUCCIONES PARA VCONTAINER.
    /// Hereda de 'LifetimeScope', que es la clase base de VContainer para un
    /// "ámbito de vida" (en este caso, toda la duración del juego).
    /// Su única misión es decirle a VContainer QUÉ construir y CÓMO construirlo.
    /// </summary>
    public class GameLifetimeScope : LifetimeScope
    {
        // --- ESTADO INTERNO --- //
        // Campo en el Inspector para decirle a Unity dónde buscar nuestras configuraciones.
        [SerializeField] private string _switchConfigsPath = "SwitchConfigs";
        [SerializeField] private string _soundLibrariesPath = "SoundLibraries"; // Añade esto


        /// <summary>
        /// VContainer lo llamará automáticamente al inicio.
        /// El 'builder' es la herramienta que usamos para escribir las instrucciones.
        /// </summary>
        protected override void Configure(IContainerBuilder builder)
        {

            // --- INSTRUCCIÓN #1: REGISTRAR EL BUS DE EVENTOS ---

            // builder.Register<T>(Lifetime): Le decimos a VContainer "prepárate para construir un objeto de tipo T".
            //   - Register<EventBus>: La pieza concreta que queremos construir es nuestra clase 'EventBus'.
            //   - Lifetime.Singleton: Esta es una regla MUY importante. Le decimos:
            //     "Quiero que crees ESTA PIEZA UNA SOLA VEZ, y que CUALQUIERA en todo el juego
            //     que pida un mensajero, reciba esta MISMA Y ÚNICA instancia".
            //     Es la "Estación de Radio Central", no radios de bolsillo individuales.

            // .As<T>(): Le decimos "Bajo qué nombre o interfaz la gente va a pedir esta pieza".
            //   - .As<IEventBus>(): "Cuando alguien pida una pieza que cumpla con la interfaz 'IEventBus',
            //     entrégale la instancia Singleton de 'EventBus' que has creado".
            //     Esto nos permite que el resto de nuestro código solo conozca el CONTRATO, no la implementación.

            builder.Register<EventBus>(Lifetime.Singleton).As<IEventBus>();


            //  Buscaremos en la lista de Resources las fichas de datos
            //  Cargaremos todas las fichas segun la ruta de la carpeta
            //  Posteriormente las registraremos para estar disponibles
            //  para la inyección futura

            var switchConfigs = Resources.LoadAll<SwitchConfigData>(_switchConfigsPath).ToList();

            builder.RegisterInstance(switchConfigs);

            var soundLibrary = Resources.Load<SoundLibrary>(_soundLibrariesPath + "/SoundLibrary_Interaction");

            builder.RegisterInstance(soundLibrary);


            // --- INSTRUCCIÓN #2: REGISTRAR NUESTRO OYENTE DE PRUEBA ---

            // Le decimos a VContainer que construya una instancia Singleton
            // de nuestro InteractionDebugLogger.
            // .AsImplementedInterfaces() es un atajo que le dice a VContainer
            // "Regístralo también bajo cualquier interfaz que este en la instancia", en este
            // caso, la interfaz de VContainer IInitializable. Así VContainer sabrá que
            // tiene que llamar a su método Initialize().
            builder.Register<InteractionDebugLogger>(Lifetime.Singleton).AsImplementedInterfaces();

            // --- INSTRUCCIÓN #3: REGISTRAR EL INTÉRPRETE ---
            builder.Register<InteractionSystem>(Lifetime.Singleton).As<IInteractionSystem, IInitializable>();

            // --- INSTRUCCIÓN #4: REGISTRAR EL CEREBRO ---
            builder.Register<TruckStateService>(Lifetime.Singleton).As<ITruckStateService, IInitializable>();

            // --- INSTRUCCIÓN #5: REGISTRAR EL SONIDO ---
            builder.Register<SoundService>(Lifetime.Singleton).AsImplementedInterfaces();

            // --- INSTRUCCIÓN #6: REGISTRAR EL ESTADO DEL JUGADOR ---
            builder.Register<PlayerStateService>(Lifetime.Singleton).As<IPlayerStateService, IInitializable>();

        }
    }
}