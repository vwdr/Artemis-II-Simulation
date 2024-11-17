using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class CSVReader : MonoBehaviour {
    [SerializeField]
    string pathToFile;

    Dictionary<string, string[]> data = new Dictionary<string, string[]>();

    private void Start()
    {
        var rows = File.ReadLines(pathToFile);

        string[] columnNames = { };
        int columnCount = 0;
        int rowCount = -1;
        foreach (var row in rows) {
            if (rowCount == -1) {
                columnNames = row.Split(",");
                columnCount = columnNames.Length;
            }

            rowCount++;
        }

        int rowNum = 0;
        bool isFirst = true;
        string[,] columnDatas = new string[columnCount, rowCount];
        foreach (var row in rows) {
            if (isFirst) {
                isFirst = false;
                continue;
            }

            var rowData = row.Split(",");
            for (int i = 0; i < rowData.Length; i++) {
                columnDatas[i, rowNum] = rowData[i];
            }
            rowNum++;
        }

        for (int i = 0; i < columnCount; i++) {
            data[columnNames[i]] = Enumerable.Range(0, columnDatas.GetLength(1))
                .Select(x => columnDatas[i, x])
                .ToArray();
        }
    }

    public string GetData(string column, int row)
    {
        return data[column][row];
    }
}
