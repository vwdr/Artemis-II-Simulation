using System;
using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using UnityEngine;

public class Satellite : MonoBehaviour {
    [SerializeField]
    HPTransform rocket;
    [SerializeField]
    string codeName;
    [SerializeField]
    double dishWidth;
    [SerializeField]
    bool satelliteEnabled;

    [SerializeField]
    double latitude;
    [SerializeField]
    double longitude;
    [SerializeField]
    double terrainHeight;

    HPTransform hpTransform;

    private void Start()
    {
        var latitude = this.latitude * Math.PI / 180;
        var longitude = this.longitude * Math.PI / 180;
        var radius = 6378.137 + terrainHeight;

        hpTransform = GetComponent<HPTransform>();
        hpTransform.SetLocalPosition(new double3(
            Math.Cos(latitude) * Math.Cos(longitude),
            Math.Cos(latitude) * Math.Sin(longitude),
            Math.Sin(latitude)
        ) * radius);
        hpTransform.LocalRotation = Quaternion.LookRotation(hpTransform.LocalPosition.ToVector3());
    }

    private void FixedUpdate()
    {
        //Debug.Log((hpTransform.UniversePosition - rocket.UniversePosition).ToVector3().magnitude);
    }
}
