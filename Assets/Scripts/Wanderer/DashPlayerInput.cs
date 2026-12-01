using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class DashPlayerInput : MonoBehaviour
{
    [SerializeField] private SplinedDashAction dash;
    [SerializeField] private MoveAction motion;

    private Vector3 lastReadDirection;
    private int latestCommandedDash = 0;

    private void OnEnable () => dash.Settings.Input.performed += HandleInput;
    private void OnDisable () => dash.Settings.Input.performed -= HandleInput;

    private void Update () {
        if (dash.CurrentDashId != latestCommandedDash || !dash.IsDashing)
            return;

        if (dash.NormalizedTime > dash.Settings.DirectionReadGraceNormalizedTime)
            return;

        if (motion.ImmediateNonZeroDirection == lastReadDirection)
            return;

        lastReadDirection = motion.ImmediateNonZeroDirection;
        Vector3 newEnd = (Vector3) dash.Spline[0].Position + motion.ImmediateNonZeroDirection * dash.Settings.Distance;
        dash.Spline.Insert(dash.Spline.Count - 1, new((float3) transform.position));
        dash.Spline.SetKnot(dash.Spline.Count - 1, new((float3) newEnd));
    }

    private void HandleInput (InputAction.CallbackContext context)
    {
        if (dash.TryDash(new Vector3[] { transform.position,
                                         transform.position + dash.Settings.Distance * motion.ImmediateNonZeroDirection }))
        {
            latestCommandedDash = dash.CurrentDashId;
            lastReadDirection = motion.ImmediateNonZeroDirection;
        }
    }
}
