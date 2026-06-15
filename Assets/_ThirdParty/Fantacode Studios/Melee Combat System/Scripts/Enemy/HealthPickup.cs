using UnityEngine;
using FS_ThirdPerson;
using System;

namespace FS_CombatSystem
{
    public class HealthPickup : MonoBehaviour
    {
        [Header("Configuración de Curación")]
        [SerializeField] private float healthAmount = 25f;
        [Tooltip("Si es true, cura un porcentaje de la vida máxima")]
        [SerializeField] private bool isPercentage = false;

        [Header("Efectos")]
        [SerializeField] private AudioClip pickupSound;
        [SerializeField] private GameObject pickupVFX;
        [SerializeField] private float volumeScale = 1f;

        [Header("Debug - Posición y Tamaño")]
        [SerializeField] private bool enableDebug = true;
        [SerializeField] private Vector3 positionOffset = Vector3.zero;
        [SerializeField] private Vector3 scale = Vector3.one;
        [SerializeField] private Vector3 rotation = Vector3.zero;

        [Header("Debug - Trigger")]
        [SerializeField] private float triggerRadius = 1f;
        [SerializeField] private Vector3 triggerOffset = Vector3.zero;

        [Header("Comportamiento")]
        [SerializeField] private float lifetime = 30f; // Tiempo antes de desaparecer
        [SerializeField] private bool destroyOnPickup = true;

        private SphereCollider triggerCollider;
        private bool wasPickedUp = false;

        private void Start()
        {
            // Aplicar transformaciones de debug
            transform.localPosition += positionOffset;
            transform.localScale = scale;
            transform.localRotation = Quaternion.Euler(rotation);

            // Configurar el trigger collider
            SetupTrigger();

            // Destruir después del lifetime
            if (lifetime > 0)
            {
                Destroy(gameObject, lifetime);
            }
        }

        private void SetupTrigger()
        {
            // Buscar un collider existente o crear uno nuevo
            triggerCollider = GetComponent<SphereCollider>();

            if (triggerCollider == null)
            {
                triggerCollider = gameObject.AddComponent<SphereCollider>();
            }

            triggerCollider.isTrigger = true;
            triggerCollider.radius = triggerRadius;
            triggerCollider.center = triggerOffset;

            if (enableDebug)
            {
                Debug.Log($"[HealthPickup] Trigger configurado - Radio: {triggerRadius}, Offset: {triggerOffset}");
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (wasPickedUp) return;

            // Verificar si es el jugador
            var player = other.GetComponent<PlayerController>();
            if (player == null)
            {
                player = other.GetComponentInParent<PlayerController>();
            }

            if (player != null)
            {
                var meleeFighter = player.GetComponent<MeleeFighter>();
                if (meleeFighter != null && meleeFighter.damagable != null)
                {
                    Pickup(meleeFighter);
                }
            }
        }

        private void Pickup(MeleeFighter player)
        {
            if (wasPickedUp) return;
            wasPickedUp = true;

            // Calcular cantidad de curación
            float healAmount = healthAmount;
            if (isPercentage)
            {
                healAmount = player.damagable.MaxHealth * (healthAmount / 100f);
            }

            // Curar al jugador usando UpdateHealth
            float currentHealth = player.damagable.CurrentHealth;
            player.damagable.UpdateHealth(healAmount);
            float actualHealed = player.damagable.CurrentHealth - currentHealth;

            if (enableDebug)
            {
                Debug.Log($"[HealthPickup] Jugador curado: +{actualHealed:F1} HP " +
                         $"(Vida actual: {player.damagable.CurrentHealth:F1}/{player.damagable.MaxHealth:F1})");
            }

            // Efectos de sonido
            if (pickupSound != null)
            {
                PlayPickupSound();
            }

            // Efectos visuales
            if (pickupVFX != null)
            {
                Instantiate(pickupVFX, transform.position, Quaternion.identity);
            }

            // Destruir el pickup
            if (destroyOnPickup)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void PlayPickupSound()
        {
            GameObject sfx = new GameObject("HealthPickup_SFX");
            sfx.transform.position = transform.position;
            var audioSource = sfx.AddComponent<AudioSource>();
            audioSource.clip = pickupSound;
            audioSource.volume = volumeScale;
            audioSource.spatialBlend = 0.5f; // Mezcla entre 2D y 3D
            audioSource.Play();
            Destroy(sfx, pickupSound.length + 0.1f);

            if (enableDebug)
            {
                Debug.Log($"[HealthPickup] Sonido reproducido: {pickupSound.name}");
            }
        }

        private void OnDrawGizmos()
        {
            if (!enableDebug) return;

            // Dibujar el trigger radius
            Gizmos.color = Color.green;
            Vector3 triggerPosition = transform.position + triggerOffset;
            Gizmos.DrawWireSphere(triggerPosition, triggerRadius);

            // Dibujar dirección hacia arriba
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2f);

            // Dibujar cubo en la posición del pickup
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            Gizmos.DrawCube(transform.position, Vector3.one * 0.5f);
        }

        private void OnDrawGizmosSelected()
        {
            if (!enableDebug) return;

            // Info más detallada cuando está seleccionado
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + triggerOffset, triggerRadius * 1.1f);
        }

        // Método para testear desde el inspector
        [ContextMenu("Test Pickup Effect")]
        private void TestPickupEffect()
        {
            if (pickupSound != null)
            {
                PlayPickupSound();
            }

            if (pickupVFX != null)
            {
                Instantiate(pickupVFX, transform.position, Quaternion.identity);
            }

            Debug.Log($"[HealthPickup] Test ejecutado - Curación: {healthAmount} HP");
        }
    }
}
