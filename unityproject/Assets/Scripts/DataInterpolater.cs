using UnityEngine;

public static class DataInterpolater {
    public static void setRocketTransform(float time, Transform transform, CSVReader csvReader)
    {
        var timeData = csvReader.GetDataColumn("MISSION ELAPSED TIME (mins)");
        int index = 0;
        float timeA = -1, timeB = -1;

        for (; index < timeData.Length; index++) {
            var timeValue = float.Parse(timeData[index]);
            if (timeValue < time) timeA = timeValue;
            else if (timeValue == time) { timeA = timeValue; index = 1; break; } else { timeB = timeValue; break; }
        }

        if (timeA == -1) throw new System.Exception("How the hell am I here?");

        // km
        Vector3 posA = new Vector3(
            float.Parse(csvReader.GetData("Rx(km)[J2000-EARTH]", index - 1)),
            float.Parse(csvReader.GetData("Ry(km)[J2000-EARTH]", index - 1)),
            float.Parse(csvReader.GetData("Rz(km)[J2000-EARTH]", index - 1))
        );

        if (timeB == -1) {
            transform.position = posA;
            return;
        }

        // km
        Vector3 posB = new Vector3(
            float.Parse(csvReader.GetData("Rx(km)[J2000-EARTH]", index)),
            float.Parse(csvReader.GetData("Ry(km)[J2000-EARTH]", index)),
            float.Parse(csvReader.GetData("Rz(km)[J2000-EARTH]", index))
        );

        // km/m
        Vector3 velA = new Vector3(
            float.Parse(csvReader.GetData("Vx(km/s)[J2000-EARTH]", index - 1)),
            float.Parse(csvReader.GetData("Vy(km/s)[J2000-EARTH]", index - 1)),
            float.Parse(csvReader.GetData("Vz(km/s)[J2000-EARTH]", index - 1))
        ) * 60;

        Vector3 velB = new Vector3(
            float.Parse(csvReader.GetData("Vx(km/s)[J2000-EARTH]", index)),
            float.Parse(csvReader.GetData("Vy(km/s)[J2000-EARTH]", index)),
            float.Parse(csvReader.GetData("Vz(km/s)[J2000-EARTH]", index))
        ) * 60;

        float timeDifference = timeB - timeA;

        Vector3 avgAcceleration = (velB - velA) / timeDifference;
        var t = time - timeA;
        if (timeA == 0) {
            Vector3 avgJerk = avgAcceleration / time; // 3rd derivative
            transform.position = posA + velA * t + .333f * avgJerk * t * t * t;
        } else {
            transform.position = posA + velA * t + .5f * avgAcceleration * t * t;
        }

        //Debug.Log(time);
    }

    public static void setEarthTransform(float time, Transform transform, CSVReader csvReader)
    {
        // do some other math
    }

    public static void setMoonTransform(float time, Transform transform, CSVReader csvReader)
    {
        // do some other math
    }

    // setSunTransform if we can get enough data
}
