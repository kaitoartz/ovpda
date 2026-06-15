using FS_ThirdPerson;
using Unity.Cinemachine;
using UnityEngine;

public class HandheldCamera : MonoBehaviour
{
    [Header("Cinemachine")]
    [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
    private LocomotionController _input;

    public GameObject CinemachineCameraTarget;
    [Tooltip("Cinemachine Virtual Camera with Basic Multi Channel Perlin")]
    public CinemachineCamera cinemachineVirtualCamera;

    [Tooltip("Amplitude Gain when walking")]
    public float walkAmplitudeGain = 0.1f;

    [Tooltip("Frequency Gain when walking")]
    public float walkFrequencyGain = 0.1f;

    [Tooltip("Amplitude Gain when sprinting")]
    public float sprintAmplitudeGain = 0.3f;

    [Tooltip("Frequency Gain when sprinting")]
    public float sprintFrequencyGain = 0.3f;

    [Tooltip("Smooth time for noise transition")]
    public float noiseTransitionSmoothTime = 0.2f;

    // Cinemachine noise component
    private CinemachineBasicMultiChannelPerlin noiseComponent;

    [Tooltip("How far in degrees can you move the camera up")]
    public float TopClamp = 70.0f;

    [Tooltip("How far in degrees can you move the camera down")]
    public float BottomClamp = -30.0f;

    [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
    public float CameraAngleOverride = 0.0f;

    [Tooltip("For locking the camera position on all axis")]
    public bool LockCameraPosition = false;

    // cinemachine
    private float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;

    private void Start()
    {
        _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;

        _input = GetComponent<LocomotionController>();

        // Initialize Cinemachine noise component
        InitializeCinemachineNoise();
    }

    private void Update()
    {
        UpdateCinemachineNoise();
    }

    private void InitializeCinemachineNoise()
    {
        if (cinemachineVirtualCamera != null)
        {
            noiseComponent = cinemachineVirtualCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();

            if (noiseComponent == null)
            {
                Debug.LogError("CinemachineVirtualCamera doesn't have Basic Multi Channel Perlin component!");
            }
        }
        else
        {
            Debug.LogError("CinemachineVirtualCamera reference not set!");
        }
    }

    /*private void CameraRotation()
    {
        // if there is an input and camera position is not fixed
        if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
        {
            //Don't multiply mouse input by Time.deltaTime;
            float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;

            _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier;
            _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier;
        }

        // clamp our rotations so our values are limited 360 degrees
        _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
        _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

        // Cinemachine will follow this target
        CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
            _cinemachineTargetYaw, 0.0f);
    }*/

    private void UpdateCinemachineNoise()
    {
        if (_input.enableSprint && _input.moveSpeed != 0 && _input.IsGrounded)
        {
            // Sprinting
            noiseComponent.AmplitudeGain = sprintAmplitudeGain;
            noiseComponent.FrequencyGain = sprintFrequencyGain;
        }
        else if (_input.moveSpeed != 0 && _input.IsGrounded)
        {
            // Walking
            noiseComponent.AmplitudeGain = walkAmplitudeGain;
            noiseComponent.FrequencyGain = walkFrequencyGain;
        }

    }
}
