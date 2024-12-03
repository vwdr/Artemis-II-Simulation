using Unity.Geospatial.HighPrecision;
using UnityEngine;

public class Rocket : MonoBehaviour {
    [SerializeField]
    CSVReader csvReader;

    HPTransform hpTransform;

    private void Start()
    {
        hpTransform = GetComponent<HPTransform>();
    }

    private void FixedUpdate()
    {
        DataInterpolater.SetRocketTransform(TimeKeeper.instance.elapsedTime, hpTransform, csvReader);
    }
}
