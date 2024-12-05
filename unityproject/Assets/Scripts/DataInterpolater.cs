using Unity.Geospatial.HighPrecision;
using Unity.Mathematics;
using UnityEngine;

public static class DataInterpolater {
    public static double3 GetRocketVelocity(double time, CSVReader csvReader)
    {
        var timeData = csvReader.GetDataColumn("MISSION ELAPSED TIME (mins)");
        int index = 0;
        double timeA = -1, timeB = -1;

        for (; index < timeData.Length; index++) {
            var timeValue = double.Parse(timeData[index]);
            if (timeValue <= time) timeA = timeValue;
            else { timeB = timeValue; break; }
        }

        if (timeA == -1) throw new System.Exception("Invalid Time");

        // km
        var posA = new double3(
            double.Parse(csvReader.GetData("Rx(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("Ry(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("Rz(km)[J2000-EARTH]", index - 1))
        );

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
            return (posB - posA) / timeDifference;
        } else {
            double3 avgAcceleration = (velB - velA) / timeDifference;
            return velA + avgAcceleration * t;
        }
    }
    
    private static double3 GetRocketPosition(double time, CSVReader csvReader)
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
    }

    public static void SetRocketTransform(double time, HPTransform transform, CSVReader csvReader)
    {
        var pos = GetRocketPosition(time, csvReader);
        transform.LocalPosition = pos;

        var lookPos1 = pos;
        try { lookPos1 = GetRocketPosition(time - .5, csvReader); } catch { }
        var lookPos2 = GetRocketPosition(time + .5, csvReader);
        var difference = lookPos2 - lookPos1;
        transform.LocalRotation = Quaternion.LookRotation(new Vector3((float)difference.x, (float)difference.y, (float)difference.z));
    }

    public static void SetEarthTransform(double time, HPTransform transform, CSVReader csvReader)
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
            double.Parse(csvReader.GetData("EARTH Rx(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("EARTH Ry(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("EARTH Rz(km)[J2000-EARTH]", index - 1))
        );

        if (timeB == -1) {
            transform.SetLocalPosition(posA);
            return;
        }

        // km
        var posB = new double3(
            double.Parse(csvReader.GetData("EARTH Rx(km)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("EARTH Ry(km)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("EARTH Rz(km)[J2000-EARTH]", index))
        );

        // km/m
        var velA = new double3(
            double.Parse(csvReader.GetData("EARTH Vx(km/s)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("EARTH Vy(km/s)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("EARTH Vz(km/s)[J2000-EARTH]", index - 1))
        ) * 60;

        var velB = new double3(
            double.Parse(csvReader.GetData("EARTH Vx(km/s)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("EARTH Vy(km/s)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("EARTH Vz(km/s)[J2000-EARTH]", index))
        ) * 60;

        var timeDifference = timeB - timeA;
        var t = time - timeA;

        if (timeA == 0) {
            transform.SetLocalPosition(posA + (posB - posA) * t / timeDifference);
        } else {
            double3 avgAcceleration = (velB - velA) / timeDifference;
            transform.SetLocalPosition(posA + velA * t + .5 * avgAcceleration * t * t);
        }
    }

    public static void SetMoonTransform(double time, HPTransform transform, CSVReader csvReader)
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
            double.Parse(csvReader.GetData("MOON Rx(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("MOON Ry(km)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("MOON Rz(km)[J2000-EARTH]", index - 1))
        );

        if (timeB == -1) {
            transform.SetLocalPosition(posA);
            return;
        }

        // km
        var posB = new double3(
            double.Parse(csvReader.GetData("MOON Rx(km)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("MOON Ry(km)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("MOON Rz(km)[J2000-EARTH]", index))
        );

        // km/m
        var velA = new double3(
            double.Parse(csvReader.GetData("MOON Vx(km/s)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("MOON Vy(km/s)[J2000-EARTH]", index - 1)),
            double.Parse(csvReader.GetData("MOON Vz(km/s)[J2000-EARTH]", index - 1))
        ) * 60;

        var velB = new double3(
            double.Parse(csvReader.GetData("MOON Vx(km/s)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("MOON Vy(km/s)[J2000-EARTH]", index)),
            double.Parse(csvReader.GetData("MOON Vz(km/s)[J2000-EARTH]", index))
        ) * 60;

        var timeDifference = timeB - timeA;
        var t = time - timeA;

        if (timeA == 0) {
            transform.SetLocalPosition(posA + (posB - posA) * t / timeDifference);
        } else {
            double3 avgAcceleration = (velB - velA) / timeDifference;
            transform.SetLocalPosition(posA + velA * t + .5 * avgAcceleration * t * t);
        }
    }
}
