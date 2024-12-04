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
    }
}
