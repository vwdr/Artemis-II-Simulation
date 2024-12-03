using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using UnityEngine;

public static class DataInterpolater {

    private static double3 GetRocketTransformation(double time, CSVReader csvReader)
    {
        var timeData = csvReader.GetDataColumn("MISSION ELAPSED TIME (mins)");
        int index = 0;
        double timeA = -1, timeB = -1;

        for (; index < timeData.Length; index++) {
            var timeValue = double.Parse(timeData[index]);
            if (timeValue < time) timeA = timeValue;
            else if (timeValue == time) { timeA = timeValue; index = 1; break; } else { timeB = timeValue; break; }
        }

        if (timeA == -1) throw new System.Exception("Invalid Time");

        // km
        var posA = new double3(
            double.Parse(csvReader.GetData("Rx(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("Ry(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("Rz(km)[J2000-EARTH]", index - 1))
        );

        if (timeB == -1) {
            return posA;
        }

        // km
        var posB = new double3(
            double.Parse(csvReader.GetData("Rx(km)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("Ry(km)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("Rz(km)[J2000-EARTH]", index))
        );

        // km/m
        var velA = new double3(
            double.Parse(csvReader.GetData("Vx(km/s)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("Vy(km/s)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("Vz(km/s)[J2000-EARTH]", index - 1))
        ) * 60;

        var velB = new double3(
            double.Parse(csvReader.GetData("Vx(km/s)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("Vy(km/s)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("Vz(km/s)[J2000-EARTH]", index))
        ) * 60;

        var timeDifference = timeB - timeA;
        var t = time - timeA;

        if (timeA == 0) {
            return posA + (posB - posA) * t / timeDifference;
        } else {
            double3 avgAcceleration = (velB - velA) / timeDifference;
            return posA + velA * t + .5 * avgAcceleration * t * t;
        }

        //Debug.Log(time);
    }
    public static void SetRocketTransform(double time, HPTransform transform, CSVReader csvReader)
    {
        var pos = GetRocketTransformation(time, csvReader);
        transform.LocalPosition = pos;

        var lookPos1 = pos;
        try { lookPos1 = GetRocketTransformation(time - .5, csvReader); } catch {}
        var lookPos2 = GetRocketTransformation(time + .5, csvReader);
        var difference = lookPos2 - lookPos1;
        transform.LocalRotation = Quaternion.LookRotation(new Vector3((float)difference.x, (float)difference.y, (float)difference.z));
    }

    public static void setEarthTransform(double time, Transform transform, CSVReader csvReader)
    {
        // do some other math
    }

    public static void setMoonTransform(double time, Transform transform, CSVReader csvReader)
    {
        // do some other math
    }

    // setSunTransform if we can get enough data
}
