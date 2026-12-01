using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "DashSettings", menuName = "UHz/Actions/DashSettings")]
public class DashSettings : ScriptableObject {
    [SerializeField] private InputActionReference input;

    [field: SerializeField] public float DirectionReadGraceNormalizedTime { get; private set; }
    [field: SerializeField] public float Distance { get; private set; }
    [field: SerializeField] public float Duration { get; private set; }
    [field: SerializeField] public float Cooldown { get; private set; }
    [field: SerializeField] public AnimationCurve TimeVsMotion { get; private set; }

    public InputAction Input => input.action;
}
