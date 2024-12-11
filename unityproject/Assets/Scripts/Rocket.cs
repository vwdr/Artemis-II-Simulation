using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.UI;

public class Rocket : MonoBehaviour {
    [SerializeField]
    CSVReader csvReader;
    [SerializeField]
    TextMeshProUGUI resultantVelocity;
    [SerializeField]
    TextMeshProUGUI totalDistance;

    HPTransform hpTransform;

    [SerializeField]
    GameObject stage4;
    [SerializeField]
    GameObject stage5;
    [SerializeField]
    GameObject stage6Plus;

    [SerializeField]
    GameObject travelPointPrefab1;
    [SerializeField]
    GameObject travelPointPrefab2;
    [SerializeField]
    GameObject travelPointPrefab3;
    [SerializeField]
    Transform parentOfPoints;
    [SerializeField]
    GameObject satelliteListUI;

    private void Start()
    {
        hpTransform = GetComponent<HPTransform>();

        var xColumn = csvReader.GetDataColumn("Rx(km)[J2000-EARTH]");
        var yColumn = csvReader.GetDataColumn("Ry(km)[J2000-EARTH]");
        var zColumn = csvReader.GetDataColumn("Rz(km)[J2000-EARTH]");

        for (var i = 0; i < xColumn.Length; i += 10) {
            var obj = (i > 1487) ? Instantiate(travelPointPrefab3)
                : (i > 192) ? Instantiate(travelPointPrefab2)
                : Instantiate(travelPointPrefab1);
            obj.transform.SetParent(parentOfPoints);
            var t = obj.GetComponent<HPTransform>();
            t.SetLocalPosition(new double3(
                double.Parse(xColumn[i]),
                double.Parse(yColumn[i]),
                double.Parse(zColumn[i])
            ));
        }
    }

    private void FixedUpdate()
    {
        double elapsedTime = TimeKeeper.instance.elapsedTime;

        DataInterpolater.SetRocketTransform(elapsedTime, hpTransform, csvReader);
        double3 vel = DataInterpolater.GetRocketVelocity(elapsedTime, csvReader);
        double velMag = Math.Sqrt(vel.x * vel.x + vel.y * vel.y + vel.z * vel.z);
        float distanceTraveled = DataInterpolater.GetRocketDistance(elapsedTime, csvReader);
        resultantVelocity.text = string.Format("Resultant Velocity: {0:N2} km/m", velMag);
        resultantVelocity.color = (Color.yellow * (float)(700 - velMag) + Color.green * (float)velMag) / 700;
        totalDistance.text = string.Format("\nDistance: {0:N2} km/1,111,277 km ({1:N0}%)", distanceTraveled, distanceTraveled / 1_111_2.77);
        totalDistance.color = (Color.red * (1_111_277 - distanceTraveled) + Color.green * distanceTraveled) / 1_111_277;

        if (elapsedTime < 196.1) {
            stage4.SetActive(true);
            stage5.SetActive(false);
            stage6Plus.SetActive(false);
        } else if (elapsedTime < 1491.7) {
            stage4.SetActive(false);
            stage5.SetActive(true);
            stage6Plus.SetActive(false);
        } else {
            stage4.SetActive(false);
            stage5.SetActive(false);
            stage6Plus.SetActive(true);
        }

        var satellites = FindObjectsByType<Satellite>(FindObjectsSortMode.None);
        foreach (var s in satellites) s.Setup();
        foreach (var s in satellites) s.SetBest();

        var satellitesList = new List<Satellite>(satellites);
        satellitesList.Sort();

        for (var i = 0; i < satellitesList.Count; i++) {
            var obj = satelliteListUI.transform.GetChild(i);
            
            if (satellitesList[i].linkBudget == -1) obj.GetComponentInChildren<Text>().text = satellitesList[i].codeName + " : UNAVAILABLE";
            else obj.GetComponentInChildren<Text>().text = satellitesList[i].codeName + string.Format(" : {0:N0} kpbs", satellitesList[i].linkBudget);

            if (satellitesList[i].IsBest()) obj.GetComponentInChildren<Image>().color = Color.green;
            else if (satellitesList[i].linkBudget == -1) obj.GetComponentInChildren<Image>().color = Color.red;
            else obj.GetComponentInChildren<Image>().color = Color.yellow;

            satellitesList[i].GetComponentInChildren<TextMeshPro>().color = obj.GetComponentInChildren<Image>().color;
        }
    }
}
