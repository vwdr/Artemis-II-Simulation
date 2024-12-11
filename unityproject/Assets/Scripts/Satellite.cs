using System;
using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using UnityEngine;

public class Satellite : MonoBehaviour, IComparable<Satellite> {
    public string codeName;
    public double dishWidth;

    [SerializeField]
    HPTransform rocket;
    [SerializeField]
    bool satelliteEnabled;

    [SerializeField]
    double latitude;
    [SerializeField]
    double longitude;
    [SerializeField]
    double terrainHeight;
    [SerializeField]
    CSVReader csvReader;

    public MeshRenderer line;
    public Material best;
    public Material far;
    public Material off;

    HPTransform hpTransform;
    public double linkBudget = 0;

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

    public void Setup()
    {
        DataInterpolater.SetSatellite(TimeKeeper.instance.elapsedTime, this, csvReader);
    }

    public void SetBest()
    {
        if (IsBest()) line.material = best;
    }

    public bool IsBest()
    {
        if (linkBudget == -1) return false;
        foreach (var satellite in FindObjectsByType<Satellite>(FindObjectsSortMode.None)) {
            if (satellite.linkBudget > linkBudget) return false;
        }
        return true;
    }

    public int CompareTo(Satellite other)
    {
        return other.linkBudget.CompareTo(linkBudget);
    }
}
