using UnityEngine;

public class TimeKeeper : MonoBehaviour {
    public float minutesPerSecond = 1;
    public bool isPaused = false;

    public float elapsedTime { get; private set; } = 0; // mission elapsed time in minutes

    public static TimeKeeper instance;

    private void Start()
    {
        if (instance) throw new System.Exception("Only one can remain...");
        instance = this;
    }

    private void FixedUpdate()
    {
        if (!isPaused) elapsedTime += Time.fixedDeltaTime * minutesPerSecond;
    }
}
