using System;
using TMPro;
using UnityEngine;

public class TimeKeeper : MonoBehaviour {
    public float minutesPerSecond = 1;
    public bool isPaused = false;
    public double elapsedTime = 0; // mission elapsed time in minutes
    DateTime startTime;

    [SerializeField]
    double minTime = 0;
    [SerializeField]
    double maxTime = 12983.16997;
    [SerializeField]
    TextMeshProUGUI text;
    
    public static TimeKeeper instance;

    private void Start()
    {
        if (instance) throw new Exception("Only one can remain...");
        instance = this;
        startTime = new DateTime(2024, 6, 11, 15, 25, 47);
    }

    private void FixedUpdate()
    {
        if (isPaused) return;
        elapsedTime = Math.Max(minTime, Math.Min(elapsedTime + Time.fixedDeltaTime * minutesPerSecond, maxTime));
        var currentTime = startTime.Add(new TimeSpan(0, (int)elapsedTime, (int)(elapsedTime % 1 * 60)));
        text.text = currentTime.ToString();
    }
}
