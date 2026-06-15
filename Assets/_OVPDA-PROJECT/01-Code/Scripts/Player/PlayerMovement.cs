using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidadMovimiento = 6f;
    public float velocidadRotacion = 100f;

    // Componentes
    private Rigidbody rb;

    // Input
    private float inputHorizontal;
    private float inputVertical;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Congelar rotaciones X y Z
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        ObtenerInput();
    }

    void FixedUpdate()
    {
        ManejarMovimiento();
        ManejarRotacion();
    }

    void ObtenerInput()
    {
        inputHorizontal = Input.GetAxisRaw("Horizontal");
        inputVertical = Input.GetAxisRaw("Vertical");
    }

    void ManejarMovimiento()
    {
        // Movimiento hacia adelante/atrás basado en input vertical
        Vector3 movimientoAdelante = transform.forward * inputVertical * velocidadMovimiento;

        // Aplicar movimiento manteniendo la velocidad Y actual (para gravedad)
        Vector3 velocidadFinal = new Vector3(movimientoAdelante.x, rb.linearVelocity.y, movimientoAdelante.z);
        rb.linearVelocity = velocidadFinal;
    }

    void ManejarRotacion()
    {
        // Rotación en el eje Y basada en input horizontal
        if (Mathf.Abs(inputHorizontal) > 0.1f)
        {
            float rotacion = inputHorizontal * velocidadRotacion * Time.fixedDeltaTime;
            transform.Rotate(0, rotacion, 0);
        }
    }
}