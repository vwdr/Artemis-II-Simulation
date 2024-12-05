using System;
using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Rocket : MonoBehaviour {
    [SerializeField]
    CSVReader csvReader;

    HPTransform hpTransform;

    [SerializeField]
    HPTransform cube;
    double3 origPos;

    private void Start()
    {
        hpTransform = GetComponent<HPTransform>();
        origPos = new double3(cube.LocalPosition.x, cube.LocalPosition.y, cube.LocalPosition.z);
        Debug.Log(origPos);
    }

    private void FixedUpdate()
    {
        DataInterpolater.SetRocketTransform(TimeKeeper.instance.elapsedTime, hpTransform, csvReader);
        double3 vel = DataInterpolater.GetRocketVelocity(TimeKeeper.instance.elapsedTime, csvReader);
        double velMag = Math.Sqrt(vel.x * vel.x + vel.y * vel.y + vel.z * vel.z);
        cube.SetLocalPosition(origPos + new double3(0, 0, velMag/100));
        cube.LocalScale = new Vector3(1, 1, (float)velMag/50);
    }
}
