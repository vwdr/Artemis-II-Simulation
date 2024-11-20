using UnityEngine;

public class TimeKeeper : MonoBehaviour {
    public float minutesPerSecond = 1;
    public bool isPaused = false;

    public float elapsedTime { get; private set; } = 0; // mission elapsed time in minutes

    private void FixedUpdate()
    {
        if (!isPaused) elapsedTime += Time.fixedDeltaTime * minutesPerSecond;
    }
}
