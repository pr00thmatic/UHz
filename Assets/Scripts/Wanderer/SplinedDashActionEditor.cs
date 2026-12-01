using UnityEngine;

public partial class SplinedDashAction {
    private void OnDrawGizmos() {
        if (Spline == null || Spline.Count == 0)
            return;

        for (int i=1; i<Spline.Count; i++) {
            Gizmos.DrawLine(Spline[i - 1].Position, Spline[i].Position);
        }
    }
}
