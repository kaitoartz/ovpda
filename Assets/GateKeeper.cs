using UnityEngine;
using UnityEngine.Events;

public class GateKeeper : MonoBehaviour
{
    [Header("La Puerta y Animaciones")]
    public Animator gateAnimator; // Arrastra aquí el objeto que tiene el Animator de la puerta
    public string openTriggerName = "Open";
    public string closeTriggerName = "Close";


    [Header("Misión: Matar Weones")]
    public int enemiesRequired = 2; // Cuantos enemigos hay que pitearse (2 en tu caso)

    [Header("Eventos")]
    public UnityEvent onPlayerEnterLocked; // Cuando entra pero está cerrada
    public UnityEvent onPlayerEnterUnlocked; // Cuando entra y está desbloqueada
    public UnityEvent onPlayerExit; // Cuando sale del trigger
    public UnityEvent onUnlocked; // Cuando se completa la misión

    private int deadCount = 0;
    private bool isUnlocked = false;

    // --- PARTE 1: EL CONTADOR ---

    // Esta función PÚBLICA la tienes que llamar desde el script de tus enemigos cuando mueran.
    public void AddKill()
    {
        deadCount++;
        // Debug.Log($"Llevas {deadCount} de {enemiesRequired} fiambres.");

        if (deadCount >= enemiesRequired && !isUnlocked)
        {
            isUnlocked = true;
            onUnlocked?.Invoke();
            // Debug.Log("¡Listo ctm! La puerta está desbloqueada. Pasa nomás.");
        }
    }

    // --- PARTE 2: EL TRIGGER ---

    private void OnTriggerEnter(Collider other)
    {
        // Solo el Player activa esto
        if (other.CompareTag("Player"))
        {
            if (isUnlocked)
            {
                onPlayerEnterUnlocked?.Invoke();

                // Si mató a todos, abrimos la puerta
                if (gateAnimator != null)
                {
                    gateAnimator.SetTrigger(openTriggerName);

                    // Opcional: Desactivamos este script/collider pa que no se active de nuevo
                    // GetComponent<Collider>().enabled = false; 
                }
            }
            else
            {
                onPlayerEnterLocked?.Invoke();
                // Aquí podríai poner un mensaje en pantalla o un sonido de "puerta cerrada"
                // Debug.Log("¡Todavía quedan guardias vivos wn! No se abre.");
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        // Solo el Player activa esto
        if (other.CompareTag("Player"))
        {
            onPlayerExit?.Invoke();

            if (isUnlocked && gateAnimator != null)
            {
                gateAnimator.SetTrigger(closeTriggerName);
            }
        }
    }
}