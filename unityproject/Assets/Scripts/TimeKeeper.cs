using JetBrains.Annotations;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField]
    Slider slider;
    [SerializeField]
    Toggle toggle;
    [SerializeField]
    TMP_InputField input;
    
    public static TimeKeeper instance;

    private void Start()
    {
        if (instance) throw new Exception("Only one can remain...");
        instance = this;
        startTime = new DateTime(2024, 6, 11, 15, 25, 47);
        slider.minValue = (float)minTime;
        slider.maxValue = (float)maxTime;
    }

    private void Update()
    {
        var currentTime = startTime.Add(new TimeSpan(0, (int)elapsedTime, (int)(elapsedTime % 1 * 60)));
        text.text = string.Format("Mission Time: {0:N2} minutes\n", elapsedTime) + currentTime.ToString();
        if (isPaused) return;
        elapsedTime = Math.Max(minTime, Math.Min(elapsedTime + Time.deltaTime * minutesPerSecond, maxTime));
        slider.value = (float)elapsedTime;
    }

    public void SliderValueChange() {
        elapsedTime = slider.value;
    }

    public void ToggleValueChange() {
        isPaused = toggle.isOn;
    }

    public void InputOnEndEdit() {
        minutesPerSecond = float.Parse(input.text);
    }
}
