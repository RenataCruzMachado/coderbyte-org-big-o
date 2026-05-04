using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

class Program
{
    static string MovingMedian(string arr)
    {
        List<double> parsed;

        if (arr.Trim().StartsWith("["))
        {
            parsed = JsonSerializer.Deserialize<List<double>>(arr);
        }
        else
        {
            parsed = arr.Split(',').Select(x => double.Parse(x)).ToList();
        }

        int varOcg = (int)parsed[0];
        List<double> varFiltersCg = parsed.Skip(1).ToList();
        List<double> varPcb = new List<double>();

        for (int i = 0; i < varFiltersCg.Count; i++)
        {
            int start = Math.Max(0, i - varOcg + 1);
            List<double> window = varFiltersCg.Skip(start).Take(i - start + 1).ToList();

            window.Sort();

            int mid = window.Count / 2;
            double median;

            if (window.Count % 2 == 0)
            {
                median = (window[mid - 1] + window[mid]) / 2.0;
            }
            else
            {
                median = window[mid];
            }

            varPcb.Add(median);
        }

        return string.Join(",", varPcb);
    }

    static void Main()
    {
        string input = Console.ReadLine();
        Console.WriteLine(MovingMedian(input));
    }
}