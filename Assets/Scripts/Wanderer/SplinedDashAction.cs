using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.AI;
using Unity.Mathematics;

public partial class SplinedDashAction : MonoBehaviour, IPositionDriver {
    public event System.Action<IPositionDriver> OnPositionChangeRequest;
    public event System.Func<Vector3, NavMeshHit, Vector3> OnNudgedPosition;

    public int CurrentDashId { get; private set; }
    public bool IsLocked => IsDashing;
    public bool IsDashing => NormalizedTime <= 1;
    public bool IsInCooldown => Time.time < endCooldown;

    [field: SerializeField] public DashSettings Settings { get; private set; }

    public Spline Spline { get; private set; }
    public float NormalizedTime { get; private set; } = 1.1f;
    private float endCooldown;

    void Awake () => Spline = new();

    void Update () {
        if (IsDashing)
            OnPositionChangeRequest?.Invoke(this);
    }

    public Vector3 GetPosition (Vector3 currentPosition) {
        NormalizedTime += Time.deltaTime / Settings.Duration;
        return Spline.EvaluatePosition(Settings.TimeVsMotion.Evaluate(NormalizedTime));
    }

    public Vector3 HandleNudgedPosition (Vector3 originalPosition, NavMeshHit hit) {
        AbortDash();
        return hit.position;
    }

    public bool TryDash (Vector3[] points) {
        if (IsInCooldown)
            return false;

        ForceDash(points);
        return true;
    }

    public void ForceDash (Vector3[] points) {
        Spline.Clear();
        CurrentDashId++;
        foreach (Vector3 point in points) Spline.Add((float3)point);
        NormalizedTime = 0;
        endCooldown = Time.time + Settings.Cooldown + Settings.Duration;
    }

    public void AbortDash () {
        if (NormalizedTime >= 1)
            return;

        endCooldown = Time.time + Settings.Cooldown;
        NormalizedTime = 1;
    }
}
