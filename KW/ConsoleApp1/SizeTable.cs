
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class SizeTable
{
    public string Category { get; set; }

    // Наприклад: "EU" → (34, 36, 38 ...)
    public Dictionary<string, List<float>> Sizes { get; set; }

    public SizeTable(string category)
    {
        Category = category;
        Sizes = new Dictionary<string, List<float>>();
    }

    public float GetEquivalentSize(string from, string to, float value)
    {
        if (!Sizes.ContainsKey(from) || !Sizes.ContainsKey(to))
            throw new Exception("Даних для конвертації не знайдено.");

        var fromList = Sizes[from];
        var toList = Sizes[to];

        // Найближче значення
        float closest = fromList[0];
        foreach (var v in fromList)
        {
            if (Math.Abs(v - value) < Math.Abs(closest - value))
                closest = v;
        }

        int index = fromList.IndexOf(closest);

        if (index >= 0 && index < toList.Count)
            return toList[index];

        throw new Exception("Не вдалося знайти еквівалентний розмір.");
    }
}