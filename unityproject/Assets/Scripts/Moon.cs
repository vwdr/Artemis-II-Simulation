using Unity.Geospatial.HighPrecision;
using UnityEngine;

public class Moon : MonoBehaviour {
    [SerializeField]
    CSVReader csvReader;

    HPTransform hpTransform;

    private void Start()
    {
        hpTransform = GetComponent<HPTransform>();
    }

    private void FixedUpdate()
    {
        DataInterpolater.SetMoonTransform(TimeKeeper.instance.elapsedTime, hpTransform, csvReader);
    }
}
