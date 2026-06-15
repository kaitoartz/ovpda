using UnityEngine;
using Unity.Cinemachine;

public class HandCameraController : MonoBehaviour
{
    [Header("Referencias")]
    public CinemachineCamera cinemachineCamera;
    public Transform target; // El personaje a seguir

    [Header("Movimiento Handheld Sutil")]
    [Range(0.001f, 0.02f)]
    public float intensidadTemblor = 0.005f;
    [Range(0.5f, 3f)]
    public float velocidadTemblor = 1.2f;
    [Range(0.001f, 0.01f)]
    public float intensidadBalanceo = 0.003f;
    [Range(0.3f, 2f)]
    public float velocidadBalanceo = 0.8f;

    // Variables internas
    private float tiempoTemblor;
    private float tiempoBalanceo;
    private CinemachineRotationComposer rotationComposer;

    void Start()
    {
        if (cinemachineCamera == null)
            cinemachineCamera = GetComponent<CinemachineCamera>();

        // Obtener el Rotation Composer
        rotationComposer = cinemachineCamera.GetComponent<CinemachineRotationComposer>();

        if (rotationComposer == null)
        {
            Debug.LogWarning("No se encontró CinemachineRotationComposer en la cámara. Agrega uno para que funcione el efecto handheld.");
        }

        // Configurar seguimiento si no está configurado
        if (target != null && cinemachineCamera.Target.TrackingTarget == null)
            cinemachineCamera.Target.TrackingTarget = target;
    }

    void Update()
    {
        if (rotationComposer == null) return;

        ActualizarTiempos();
        AplicarEfectoHandheld();
    }

    void ActualizarTiempos()
    {
        tiempoTemblor += Time.deltaTime * velocidadTemblor;
        tiempoBalanceo += Time.deltaTime * velocidadBalanceo;
    }

    void AplicarEfectoHandheld()
    {
        // Temblor muy sutil usando Perlin Noise
        float temblorX = (Mathf.PerlinNoise(tiempoTemblor, 0f) - 0.5f) * intensidadTemblor;
        float temblorY = (Mathf.PerlinNoise(0f, tiempoTemblor) - 0.5f) * intensidadTemblor;

        // Balanceo sutil simulando respiración o micro-movimientos
        float balanceoX = Mathf.Sin(tiempoBalanceo) * intensidadBalanceo;
        float balanceoY = Mathf.Sin(tiempoBalanceo * 1.3f) * intensidadBalanceo * 0.7f;

        // Combinar efectos
        Vector3 offsetFinal = new Vector3(
            temblorX + balanceoX,
            temblorY + balanceoY,
            0f
        );

        // Aplicar al Rotation Composer
        rotationComposer.TargetOffset = offsetFinal;
    }

    // Métodos públicos para ajustar en runtime
    public void SetIntensidad(float intensidad)
    {
        intensidadTemblor = Mathf.Clamp(intensidad, 0.001f, 0.02f);
        intensidadBalanceo = intensidadTemblor * 0.6f;
    }

    public void SetVelocidad(float velocidad)
    {
        velocidadTemblor = Mathf.Clamp(velocidad, 0.5f, 3f);
        velocidadBalanceo = velocidadTemblor * 0.7f;
    }
}