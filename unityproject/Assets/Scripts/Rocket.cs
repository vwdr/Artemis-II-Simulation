using UnityEngine;

public class Rocket : MonoBehaviour {
    [SerializeField]
    CSVReader csvReader;

    private void FixedUpdate()
    {
        DataInterpolater.setRocketTransform(TimeKeeper.instance.elapsedTime, transform, csvReader);
    }
}
