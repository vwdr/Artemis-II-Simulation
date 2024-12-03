using System;
using UnityEngine;

public class TimeKeeper : MonoBehaviour {
    public float minutesPerSecond = 1;
    public bool isPaused = false;
    public double elapsedTime = 0; // mission elapsed time in minutes

    [SerializeField]
    double minTime = 0;
    [SerializeField]
    double maxTime = 12983.16997;

    public static TimeKeeper instance;

    private void Start()
    {
        if (instance) throw new Exception("Only one can remain...");
        instance = this;
    }

    private void FixedUpdate()
    {
        if (isPaused) return;
        elapsedTime= Math.Max(minTime, Math.Min(elapsedTime + Time.fixedDeltaTime * minutesPerSecond, maxTime));
    }
}
