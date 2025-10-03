using Certificacion798AC.Core.Events;
using UnityEngine;

namespace Certificacion798AC.Data
{

    /// <summary>
    /// Contiene toda la información de configuración para un tipo de interruptor.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSwitchConfig", menuName = "Certification798AC/Data/Security/Switch Configuration")]
    public class SwitchConfigData : ScriptableObject
    {
        // --- SECCIÓN DE IDENTIFICACIÓN --- //
        [Header("Identificación")]
        [Tooltip("El mismo ID que se usa en el MetaInteractionBridge. Así los conectamos.")]
        public string InteractableID;

        [Tooltip("El tipo de bloqueo que representa.")]
        public LockType AssociatedLockType;


        // --- SECCIÓN DE LÓGICA (para el InteractionSystem) --- //
        public enum RotationAxis { X, Y, Z }

        [Header("Lógica de Interpretación de Estado")]
        [Tooltip("El eje local alrededor del cual gira el interruptor.")]
        public RotationAxis AxisOfRotation = RotationAxis.Z;

        [Tooltip("Ángulo mínimo para que se considere la zona 'OFF'.")]
        public float OffZoneStartAngle = 0f;
        [Tooltip("Ángulo máximo para que se considere la zona 'OFF'.")]
        public float OffZoneEndAngle = 40f;

        [Tooltip("Ángulo mínimo para que se considere la zona 'ON'.")]
        public float OnZoneStartAngle = 50f;
        [Tooltip("Ángulo máximo para que se considere la zona 'ON'.")]
        public float OnZoneEndAngle = 90f;

        // --- SECCIÓN VISUAL (para el futuro SnapVisuals) --- //
        [Header("Posiciones Visuales (para Snap)")]
        [Tooltip("La rotación local exacta cuando el estado es ON/Locked.")]
        public Vector3 OnRotationEuler = new Vector3(0, 0, 0);

        [Tooltip("La rotación local exacta cuando el estado es OFF/Unlocked.")]
        public Vector3 OffRotationEuler = new Vector3(0, 0, 90);
    }
}