using Unity.Geospatial.HighPrecision;
using UnityEngine;

public class Earth : MonoBehaviour {
    [SerializeField]
    CSVReader csvReader;

    HPTransform hpTransform;

    private void Start()
    {
        hpTransform = GetComponent<HPTransform>();
    }

    private void FixedUpdate()
    {
        DataInterpolater.SetEarthTransform(TimeKeeper.instance.elapsedTime, hpTransform, csvReader);
        hpTransform.LocalRotation = Quaternion.Euler(0, -(float)TimeKeeper.instance.elapsedTime * .25f, 0);
    }
}
