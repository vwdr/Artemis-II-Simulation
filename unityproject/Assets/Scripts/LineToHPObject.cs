using System;
using Unity.Geospatial.HighPrecision;
using UnityEngine;

public class LineToHPObject : MonoBehaviour {
    [SerializeField]
    HPTransform startHPTransform;
    [SerializeField]
    HPTransform endHPTransform;
    [SerializeField]
    float minWidth = 30;
    [SerializeField]
    float maxWidth = 150;
    [SerializeField]
    float forwardOffsetForCamera = 0;
    [SerializeField]
    float yOffsetForCamera = 0;

    HPTransform hpTransform;

    void Start()
    {
        hpTransform = GetComponent<HPTransform>();
    }

    void Update()
    {
        var difference = endHPTransform.UniversePosition - (startHPTransform.UniversePosition + startHPTransform.Forward * forwardOffsetForCamera + startHPTransform.Up * yOffsetForCamera);
        hpTransform.LocalRotation = Quaternion.LookRotation(difference.ToVector3());
        var distance = difference.ToVector3().magnitude;
        var width = Math.Clamp((float)Math.Log(500_000/distance) * minWidth, minWidth, maxWidth);
        if (distance < 20_000 && width < 0) width = 0;
        hpTransform.LocalScale = new Vector3(width, width, distance);
        hpTransform.LocalPosition = startHPTransform.UniversePosition + startHPTransform.Forward * forwardOffsetForCamera + startHPTransform.Up * yOffsetForCamera + difference / 2;
    }
}
