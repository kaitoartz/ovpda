using UnityEngine;
using UnityEngine.Events; // No se te olvide esta weá pa los eventos

public class ParticleCollisionTrigger : MonoBehaviour
{
    [Header("Configuración del Evento")]
    [Tooltip("Aquí arrastra la función que querís que pase cuando la partícula choque.")]
    public UnityEvent<GameObject> OnParticleHit;


    private void OnParticleCollision(GameObject other)
    {

        OnParticleHit?.Invoke(other);
    }
}