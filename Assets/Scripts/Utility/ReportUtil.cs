using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ReportUtil
{
    static string GetFilePath(string fileName)
    {
        // string directory = Path.Combine(Application.persistentDataPath);

        // if (!Directory.Exists(directory))
        //     Directory.CreateDirectory(directory);

        // return Path.Combine(directory, $"{fileName}.json");
        return Path.Combine(Application.persistentDataPath, $"{fileName}.csv");
    }

    public static void OpenDirectory()
    {
        string path = Application.persistentDataPath;
        if (!Directory.Exists(path))
        {
            Debug.LogError("Directory does not exist: " + path);
            return;
        }

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        System.Diagnostics.Process.Start("explorer.exe", path);

#elif UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        System.Diagnostics.Process.Start("open", path);

#elif UNITY_EDITOR_LINUX || UNITY_STANDALONE_LINUX
        System.Diagnostics.Process.Start("xdg-open", path);
#endif
    }


    public static void SaveReport(string name, float time, bool win, IEnumerable<Switch> switches)
    {
        string path = GetFilePath(name);
        List<string> newEntry = new List<string>() { time.ToString(CultureInfo.InvariantCulture), win.ToString() };
        foreach (var sw in switches)
            newEntry.Add(sw.ToString());

        if (File.Exists(path))
        {
            string text = File.ReadAllText(GetFilePath(name));
            string[] rows = text.Split("\n");
            IEnumerable<string>[] data = new IEnumerable<string>[rows.Length];

            for (int i = 0; i < rows.Length; i++)
            {
                data[i] = rows[i].Split(",");
            }

            if (data.First().Count() == newEntry.Count)
            {
                Export(path, data.Append(newEntry));
                return;
            }
        }


        List<string> header = new List<string>() { "time", "win" };
        foreach (var sw in switches)
            header.Add(sw.ID);

        Export(path, new IEnumerable<string>[] { header, newEntry });

    }

    static void Export(string path, IEnumerable<IEnumerable<string>> data)
    {
        string export = "";

        int dataSize = data.Count();
        for (int i = 0; i < dataSize; i++)
        {
            var row = data.ElementAt(i);
            for (int k = 0; k < row.Count(); k++)
            {
                if (k > 0) export += ",";

                export += row.ElementAt(k);
            }

            if (i < dataSize - 1)
                export += "\n";
        }

        try
        {
            Debug.Log("Writing text");
            Debug.Log(export);
            Debug.Log("At " + path);
            File.WriteAllText(path, export);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }
}