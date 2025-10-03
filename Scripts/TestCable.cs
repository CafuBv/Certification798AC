using Obi;
using UnityEngine;

public class TestCable : MonoBehaviour
{
    public ObiParticleAttachment cableEndAttachment; // Arrastra el segundo attachment aquí
    public Transform vrHand; // El transform de tu mando
    public Transform cableSocket; // El enchufe donde está el cable al principio

    void Update()
    {
        // Cuando el jugador presiona el botón de agarre cerca del extremo del cable...
        if (Input.GetKeyDown(KeyCode.G)) // Reemplaza esto con tu input de VR
        {
            // "Sueltas" el cable del enchufe y lo "pegas" a la mano
            cableEndAttachment.target = vrHand;
            cableEndAttachment.enabled = true;
        }

        // Cuando el jugador suelta el botón...
        if (Input.GetKeyUp(KeyCode.G)) // Reemplaza esto con tu input de VR
        {
            // Lógica para conectar al Enchufe_Final si está cerca,
            // o si no, lo sueltas del todo o lo devuelves al enchufe inicial.
            cableEndAttachment.target = cableSocket; // O null para que caiga
                                                     // Podrías dejarlo enabled para que se quede "pegado" al enchufe de nuevo.
        }
    }
}
