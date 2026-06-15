using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(Animator))]
public class LookAtController : MonoBehaviour
{
    [Header("Look At References")]
    public Transform objectToLookAt;
    public Transform headObject;
    public Transform headForward;

    [Header("Angle Constraints")]
    public float minAngle = -60f;
    public float maxAngle = 60f;

    [Header("Animation Rigging")]
    public MultiAimConstraint headConstraint;

    [Header("Smoothing (Optional)")]
    public bool useSmoothTransition = true;
    public float transitionSpeed = 5f;

    [Header("Debug")]
    public bool LockRotation = false;
    public float currentAngle;
    private float currentWeight = 0f;
    private float targetWeight = 0f;

    void LateUpdate()
    {
        if (LockRotation) return;
        CalculateAngleAndWeight();
        ApplyConstraintWeight();
    }

    void CalculateAngleAndWeight()
    {
        Vector3 lookDirection = (objectToLookAt.position - headObject.position).normalized;
        currentAngle = Vector3.SignedAngle(lookDirection, headForward.forward, headForward.up);

        // Determinar el peso objetivo basado en el ángulo
        if (currentAngle > maxAngle || currentAngle < minAngle)
        {
            targetWeight = 0f;
        }
        else
        {
            targetWeight = 1f;

            // Opcional: Fade gradual cerca de los límites para transición más suave
            float fadeRange = 10f; // Grados de transición gradual
            if (currentAngle > maxAngle - fadeRange)
            {
                float fadeAmount = (maxAngle - currentAngle) / fadeRange;
                targetWeight = Mathf.Clamp01(fadeAmount);
            }
            else if (currentAngle < minAngle + fadeRange)
            {
                float fadeAmount = (currentAngle - minAngle) / fadeRange;
                targetWeight = Mathf.Clamp01(fadeAmount);
            }
        }
    }

    void ApplyConstraintWeight()
    {
        // Suavizar la transición del peso si está habilitado
        if (useSmoothTransition)
        {
            currentWeight = Mathf.Lerp(currentWeight, targetWeight, transitionSpeed * Time.deltaTime);
        }
        else
        {
            currentWeight = targetWeight;
        }

        // MÉTODO CORRECTO: Obtener los datos, modificarlos y re-asignarlos
        var constraintData = headConstraint.data;
        var sourceObjects = constraintData.sourceObjects;

        // Modificar el peso del primer source object (índice 0)
        if (sourceObjects.Count > 0)
        {
            sourceObjects.SetWeight(0, currentWeight);
        }

        // Re-asignar los datos modificados al constraint
        constraintData.sourceObjects = sourceObjects;
        headConstraint.data = constraintData;
    }
}