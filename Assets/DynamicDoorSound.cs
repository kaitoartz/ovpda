using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DynamicDoorSound : MonoBehaviour
{
    private AudioSource audioSource;
    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private bool isPlaying = false;

    [Header("Ajustes del Sonido")]
    [Tooltip("Umbral de movimiento para detectar si la puerta se está moviendo")]
    public float movementThreshold = 0.01f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lastPosition = transform.position;
        lastRotation = transform.rotation;
        audioSource.playOnAwake = false;
        audioSource.loop = true;
    }

    void Update()
    {
        // Calculamos cuánto se movió y rotó desde el frame pasado
        float moveDelta = Vector3.Distance(transform.position, lastPosition);
        float rotDelta = Quaternion.Angle(transform.rotation, lastRotation);

        // Magnitud de movimiento total
        float totalMovement = moveDelta + (rotDelta * 0.01f);

        // Si se está moviendo y no está sonando, play
        if (totalMovement > movementThreshold && !isPlaying)
        {
            audioSource.Play();
            isPlaying = true;
        }
        // Si dejó de moverse y está sonando, stop
        else if (totalMovement <= movementThreshold && isPlaying)
        {
            audioSource.Stop();
            isPlaying = false;
        }

        // Actualizamos las referencias
        lastPosition = transform.position;
        lastRotation = transform.rotation;
    }
}