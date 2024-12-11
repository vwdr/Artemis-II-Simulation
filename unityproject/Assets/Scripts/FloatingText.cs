using Unity.Geospatial.HighPrecision;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField]
    HPTransform mainCamera;

    HPTransform hpTransform;

    void Start()
    {
        hpTransform = GetComponent<HPTransform>();
    }

    void Update() {
        hpTransform.UniverseRotation = Quaternion.LookRotation((-mainCamera.UniversePosition + hpTransform.UniversePosition).ToVector3());
    }
}
